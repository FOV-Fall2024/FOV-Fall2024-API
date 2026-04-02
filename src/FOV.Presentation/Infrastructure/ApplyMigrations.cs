using FOV.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace FOV.Presentation.Infrastructure;

public static class MigrationExtensions
{
    public static void ApplyMigrations(this IApplicationBuilder app)
    {
        using IServiceScope scope = app.ApplicationServices.CreateScope();

        using FOVContext dbContext = scope.ServiceProvider.GetRequiredService<FOVContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("MigrationExtensions");

        try
        {
            dbContext.Database.Migrate();
            logger.LogInformation("Database migrations applied successfully.");
        }
        catch (NpgsqlException ex) when (ex.Message.Contains("relation "AspNetRoles" already exists", StringComparison.OrdinalIgnoreCase))
        {
            logger.LogWarning(ex, "Skipping duplicate migration because AspNetRoles already exists.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while applying database migrations.");
            throw;
        }
    }
}
