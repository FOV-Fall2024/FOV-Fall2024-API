using FireSharp.Config;
using FireSharp.Interfaces;
using FireSharp.Response;
using FOV.Infrastructure.Configuration;
using Microsoft.Extensions.Options;

namespace FOV.Infrastructure.FirebaseDB;

public sealed class FCMTokenHandler
{
    private readonly FirebaseOptions _options;
    private readonly ILogger<FCMTokenHandler> _logger;

    public FCMTokenHandler(IOptions<FirebaseOptions> options, ILogger<FCMTokenHandler> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    public async Task<string?> GetFCMTokenByUserID(Guid userId, CancellationToken cancellationToken = default)
    {
        using var client = CreateClient();
        var response = await client.GetAsync($@"FCMToken/{userId}");

        if (response.StatusCode == System.Net.HttpStatusCode.BadRequest || string.IsNullOrWhiteSpace(response.Body))
        {
            return null;
        }

        return response.Body.Trim('"');
    }

    public async Task AddFCMToken(Guid userId, string token, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            throw new ArgumentException("FCM token is required.", nameof(token));
        }

        using var client = CreateClient();
        await client.SetAsync($@"FCMToken/{userId}", token);
    }

    public async Task DeleteFCMToken(Guid userId, CancellationToken cancellationToken = default)
    {
        using var client = CreateClient();
        await client.DeleteAsync($@"FCMToken/{userId}");
    }

    public async Task<string?> GetFCMToken(Guid? userId = default, CancellationToken cancellationToken = default)
    {
        using var client = CreateClient();
        FirebaseResponse response = await client.GetAsync($@"FCMToken/{userId}");

        return string.IsNullOrWhiteSpace(response.Body)
            ? null
            : response.Body.Trim('"');
    }

    private IFirebaseClient CreateClient()
    {
        if (string.IsNullOrWhiteSpace(_options.RealtimeDatabaseAuthSecret))
        {
            throw new InvalidOperationException("Firebase:RealtimeDatabaseAuthSecret is not configured.");
        }

        if (string.IsNullOrWhiteSpace(_options.RealtimeDatabaseBasePath))
        {
            throw new InvalidOperationException("Firebase:RealtimeDatabaseBasePath is not configured.");
        }

        var config = new FirebaseConfig
        {
            AuthSecret = _options.RealtimeDatabaseAuthSecret,
            BasePath = _options.RealtimeDatabaseBasePath
        };

        var client = new FireSharp.FirebaseClient(config);
        return client ?? throw new InvalidOperationException("Unable to initialize Firebase Realtime Database client.");
    }
}
