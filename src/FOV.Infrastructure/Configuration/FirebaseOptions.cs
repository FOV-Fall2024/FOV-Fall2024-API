namespace FOV.Infrastructure.Configuration;

public sealed class FirebaseOptions
{
    public const string SectionName = "Firebase";

    public string ApiKey { get; set; } = string.Empty;
    public string Bucket { get; set; } = string.Empty;
    public string RealtimeDatabaseBasePath { get; set; } = string.Empty;
    public string RealtimeDatabaseAuthSecret { get; set; } = string.Empty;
    public string FcmProjectId { get; set; } = string.Empty;
    public string FcmServiceAccountJson { get; set; } = string.Empty;
}
