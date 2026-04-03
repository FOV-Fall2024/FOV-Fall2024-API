using System.Net;
using System.Text;
using FluentValidation;
using FOV.Domain.Entities.UserAggregator;
using FOV.Infrastructure.Configuration;
using FOV.Infrastructure.Data;
using FOV.Presentation.Infrastructure.Settings;
using FOV.Infrastructure.Data.Configurations;
using Google;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Polly;
using Polly.Extensions.Http;
using StackExchange.Redis;

namespace FOV.Presentation.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddPresentationDI(this IServiceCollection services, string connectionString, WebApplicationBuilder builder)
    {
        services.Configure<ElasticSettings>(builder.Configuration.GetSection("ElasticSettings"));
        services.Configure<AppSecuritySettings>(builder.Configuration.GetSection(AppSecuritySettings.SectionName));
        services.Configure<FirebaseOptions>(builder.Configuration.GetSection(FirebaseOptions.SectionName));
        services.AddValidatorsFromAssembly(typeof(Program).Assembly);

        services.AddSignalR();
        services.AddOutputCache();
        services.AddHttpClient();
        services.AddHttpClient(nameof(CloudMessagingHandlers), client =>
        {
            client.Timeout = TimeSpan.FromSeconds(10);
        }).AddPolicyHandler((_) => CreateFirebaseRetryPolicy());

        var appSecuritySettings = builder.Configuration
            .GetSection(AppSecuritySettings.SectionName)
            .Get<AppSecuritySettings>() ?? new AppSecuritySettings();

        services.AddDbContextPool<FOVContext>(options =>
        {
            options.UseNpgsql(connectionString);
            if (appSecuritySettings.EnableDetailedErrors)
            {
                options.EnableSensitiveDataLogging();
                options.EnableDetailedErrors();
            }
        });

        services.AddScoped<ApplicationDbContextInitializer>();
        services.AddSingleton(TimeProvider.System);

        services.AddSingleton<IConnectionMultiplexer>(sp =>
        {
            var redisConnection = builder.Configuration["ConnectionStrings:RedisConnection"];
            if (string.IsNullOrWhiteSpace(redisConnection))
            {
                throw new InvalidOperationException("ConnectionStrings:RedisConnection is not configured.");
            }

            var configuration = ConfigurationOptions.Parse(redisConnection, true);
            configuration.AbortOnConnectFail = false;
            configuration.ConnectRetry = 3;
            configuration.ConnectTimeout = 5000;
            configuration.SyncTimeout = 5000;

            return ConnectionMultiplexer.Connect(configuration);
        });

        services.AddScoped<IDatabase>(sp =>
        {
            var connectionMultiplexer = sp.GetRequiredService<IConnectionMultiplexer>();
            return connectionMultiplexer.GetDatabase();
        });

        builder.Services.AddIdentity<User, ApplicationRole>()
            .AddEntityFrameworkStores<FOVContext>()
            .AddDefaultTokenProviders();

        services.AddScoped<RoleManager<ApplicationRole>>();

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = builder.Configuration["JWTSecretKey:ValidIssuer"] ?? throw new InvalidOperationException("JWTSecretKey:ValidIssuer is not configured."),
                ValidAudience = builder.Configuration["JWTSecretKey:ValidAudience"] ?? throw new InvalidOperationException("JWTSecretKey:ValidAudience is not configured."),
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWTSecretKey:SecretKey"] ?? throw new InvalidOperationException("JWTSecretKey:SecretKey is not configured."))),
                ClockSkew = TimeSpan.FromSeconds(1)
            };

            options.Events = new JwtBearerEvents
            {
                OnChallenge = context =>
                {
                    context.HandleResponse();
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    context.Response.ContentType = "application/json";
                    var result = Newtonsoft.Json.JsonConvert.SerializeObject(new
                    {
                        message = "You need to log in to access this resource."
                    });
                    return context.Response.WriteAsync(result);
                }
            };
        });

        services.Configure<CookiePolicyOptions>(options =>
        {
            options.MinimumSameSitePolicy = SameSiteMode.None;
            options.Secure = CookieSecurePolicy.Always;
        });

        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo { Title = "FOV API", Version = "v1" });
            c.EnableAnnotations();
            c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                In = ParameterLocation.Header,
                Description = "Please enter a valid JWT token",
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                BearerFormat = "JWT",
                Scheme = "bearer",
            });
            c.OperationFilter<AuthorizeOperationFilter>();

            c.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    Array.Empty<string>()
                }
            });
        });

        services.AddDataProtection();

        ValidateCriticalConfiguration(builder.Configuration, appSecuritySettings);

        return services;
    }

    public static async Task InitializeDatabaseAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var initializer = scope.ServiceProvider.GetRequiredService<ApplicationDbContextInitializer>();

        await initializer.InitialiseAsync();
        await initializer.SeedAsync();
    }

    private static void ValidateCriticalConfiguration(ConfigurationManager configuration, AppSecuritySettings appSecuritySettings)
    {
        _ = configuration["JWTSecretKey:ValidIssuer"]
            ?? throw new InvalidOperationException("JWTSecretKey:ValidIssuer is not configured.");
        _ = configuration["JWTSecretKey:ValidAudience"]
            ?? throw new InvalidOperationException("JWTSecretKey:ValidAudience is not configured.");

        var jwtSecret = configuration["JWTSecretKey:SecretKey"]
            ?? throw new InvalidOperationException("JWTSecretKey:SecretKey is not configured.");

        if (jwtSecret.Length < 32)
        {
            throw new InvalidOperationException("JWTSecretKey:SecretKey must be at least 32 characters long.");
        }

        if (!appSecuritySettings.AllowAnyCorsOriginWhenOriginsMissing && appSecuritySettings.AllowedOrigins.Length == 0)
        {
            throw new InvalidOperationException(
                "AppSecurity:AllowedOrigins must contain at least one origin unless AppSecurity:AllowAnyCorsOriginWhenOriginsMissing is enabled.");
        }
    }

    private static IAsyncPolicy<HttpResponseMessage> CreateFirebaseRetryPolicy()
    {
        return HttpPolicyExtensions
            .HandleTransientHttpError()
            .OrResult(response => response.StatusCode == HttpStatusCode.TooManyRequests)
            .WaitAndRetryAsync(
                3,
                attempt => TimeSpan.FromMilliseconds(200 * attempt),
                (outcome, delay, attempt, _) =>
                {
                    Console.WriteLine(
                        "Retrying Firebase HTTP request. Attempt {0}, Delay {1}ms, StatusCode {2}",
                        attempt,
                        delay.TotalMilliseconds,
                        outcome.Result?.StatusCode);
                });
    }
}
