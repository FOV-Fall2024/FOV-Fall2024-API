using FireSharp.Response;
using FOV.Infrastructure.Helpers.FirebaseHandler;

namespace FOV.Infrastructure.FirebaseDB;

public sealed class FCMTokenHandler
{
    private readonly FirebaseClientFactory _firebaseClientFactory;
    private readonly ILogger<FCMTokenHandler> _logger;

    public FCMTokenHandler(FirebaseClientFactory firebaseClientFactory, ILogger<FCMTokenHandler> logger)
    {
        _firebaseClientFactory = firebaseClientFactory;
        _logger = logger;
    }

    public async Task<string?> GetFCMTokenByUserID(Guid userId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        using var client = _firebaseClientFactory.CreateRealtimeDatabaseClient();
        var response = await client.GetAsync($@"FCMToken/{userId}");

        if (response.StatusCode == System.Net.HttpStatusCode.BadRequest || string.IsNullOrWhiteSpace(response.Body))
        {
            _logger.LogInformation("FCM token not found for user {UserId}.", userId);
            return null;
        }

        return response.Body.Trim('"');
    }

    public async Task AddFCMToken(Guid userId, string token, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (string.IsNullOrWhiteSpace(token))
        {
            throw new ArgumentException("FCM token is required.", nameof(token));
        }

        using var client = _firebaseClientFactory.CreateRealtimeDatabaseClient();
        await client.SetAsync($@"FCMToken/{userId}", token);
    }

    public async Task DeleteFCMToken(Guid userId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        using var client = _firebaseClientFactory.CreateRealtimeDatabaseClient();
        await client.DeleteAsync($@"FCMToken/{userId}");
    }

    public async Task<string?> GetFCMToken(Guid? userId = default, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (userId is null || userId == Guid.Empty)
        {
            _logger.LogWarning("Skipping FCM token lookup because userId is missing.");
            return null;
        }

        using var client = _firebaseClientFactory.CreateRealtimeDatabaseClient();
        FirebaseResponse response = await client.GetAsync($@"FCMToken/{userId}");

        return string.IsNullOrWhiteSpace(response.Body)
            ? null
            : response.Body.Trim('"');
    }
}
