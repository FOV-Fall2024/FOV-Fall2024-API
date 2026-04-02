using FOV.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace FOV.Presentation.Infrastructure;

public static class MigrationExtensions
{
    public static void ApplyMigrations(this IApplicationBuilder app)
    {
        using IServiceScope scope = app.ApplicationServices.CreateScope();
        using FOVContext dbContext = scope.ServiceProvider.GetRequiredService<FOVContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<FOVContext>>();

        try
        {
            dbContext.Database.Migrate();
        }
        catch (PostgresException ex) when (ex.SqlState == "42P07")
        {
            logger.LogWarning(ex, "Database relation already exists. Skipping duplicate migration application.");
        }
    }
}

