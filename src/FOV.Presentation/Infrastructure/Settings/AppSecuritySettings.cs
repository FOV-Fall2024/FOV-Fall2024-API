namespace FOV.Presentation.Infrastructure.Settings;

public sealed class AppSecuritySettings
{
    public const string SectionName = "AppSecurity";

    public bool ApplyMigrationsOnStartup { get; set; }
    public bool EnableSwagger { get; set; }
    public bool EnableDetailedErrors { get; set; }
    public bool EnableElasticMaintenanceEndpoints { get; set; }
    public string[] AllowedOrigins { get; set; } = [];
    public bool AllowAnyCorsOriginWhenOriginsMissing { get; set; }
}
