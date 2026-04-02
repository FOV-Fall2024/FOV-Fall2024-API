using FOV.Application;
using FOV.Infrastructure.Notifications.Web.SignalR.Notification.Setup;
using FOV.Infrastructure.Notifications.Web.SignalR.Order.Setup;
using FOV.Infrastructure;
using FOV.Presentation.Infrastructure.Middleware;
using FOV.Presentation.Infrastructure;
using FOV.Presentation.Infrastructure.Settings;
using Microsoft.Extensions.Options;
using OpenTelemetry.Metrics;
using Prometheus;
using Swashbuckle.AspNetCore.SwaggerUI;

var builder = WebApplication.CreateBuilder(args);
var conn = builder.Configuration.GetConnectionString("PostgresConnection")
    ?? throw new InvalidOperationException("ConnectionStrings:PostgresConnection is not configured.");

// Add services to the container
builder.Services.AddInfrastructureDI();
builder.Services.AddApplicationDI();
builder.Services.AddControllers();
builder.Services.AddPresentationDI(conn, builder);
builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy", policyBuilder =>
    {
        var securitySettings = builder.Configuration
            .GetSection(AppSecuritySettings.SectionName)
            .Get<AppSecuritySettings>() ?? new AppSecuritySettings();

        if (securitySettings.AllowedOrigins.Length == 0)
        {
            return;
        }

        policyBuilder
            .WithOrigins(securitySettings.AllowedOrigins)
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials();
    });
});

builder.Services.AddOpenTelemetry().WithMetrics(x =>
{
    x.AddPrometheusExporter();
    x.AddMeter("Microsoft.AspNetCore.Hosting", "Microsoft.AspNetCore.Server.Kestrel");
    x.AddView("request-duration", new ExplicitBucketHistogramConfiguration
    {
        Boundaries = [0, 0.005, 0.01, 0.025, 0.05, 0.075, 0.1, 0.25, 0.5, 0.7]
    });
});

var app = builder.Build();
var securitySettings = app.Services.GetRequiredService<IOptions<AppSecuritySettings>>().Value;

// Configure the HTTP request pipeline.
if (securitySettings.EnableSwagger)
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");
        c.DefaultModelExpandDepth(0);
        c.DefaultModelsExpandDepth(-1);
        c.DefaultModelRendering(ModelRendering.Example);
        c.DisplayOperationId();
        c.DisplayRequestDuration();
        c.DocExpansion(DocExpansion.None);
        c.EnableDeepLinking();
        c.EnableFilter();
        c.ShowExtensions();
        c.EnableValidator();
    });
}

if (securitySettings.ApplyMigrationsOnStartup)
{
    app.ApplyMigrations();
}

await app.InitializeDatabaseAsync();

app.UseHttpsRedirection();

// Add UseRouting here before UseEndpoints
app.UseRouting();

// Middleware that runs after routing and before endpoints
app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseCookiePolicy();
app.UseHttpMetrics();

app.UseAuthentication();
app.UseCors("CorsPolicy");
app.UseAuthorization();

// Map the default Identity API endpoints except for registration
app.MapHub<OrderHub>("order-hub").RequireCors("CorsPolicy");
app.MapHub<NotificationHub>("notification-hub").RequireCors("CorsPolicy");
// app.MapIdentityApi<User>();

// UseEndpoints after UseRouting
app.UseEndpoints(endpoints =>
{
    endpoints.MapControllers();
    endpoints.MapMetrics("/internal/metrics");
});

app.Run();
