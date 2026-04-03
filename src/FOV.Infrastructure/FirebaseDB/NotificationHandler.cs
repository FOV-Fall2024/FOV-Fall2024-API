using FOV.Infrastructure.Helpers.FirebaseHandler;

namespace FOV.Infrastructure.FirebaseDB;

internal sealed class NotificationHandler
{
    private readonly FirebaseClientFactory _firebaseClientFactory;
    private readonly ILogger<NotificationHandler> _logger;

    public NotificationHandler(FirebaseClientFactory firebaseClientFactory, ILogger<NotificationHandler> logger)
    {
        _firebaseClientFactory = firebaseClientFactory;
        _logger = logger;
    }

    public Task NewOrder(DateTime dateTime, string table, CancellationToken cancellationToken = default)
    {
        string notification = $"New order placed at {table}.";
        return SetMessageAsync(notification, cancellationToken);
    }

    public Task ServeOrder(string table, CancellationToken cancellationToken = default)
    {
        string notification = $"Order ready! The food is prepared and ready to be served at {table}.";
        return SetMessageAsync(notification, cancellationToken);
    }

    private async Task SetMessageAsync(string notification, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        using var client = _firebaseClientFactory.CreateRealtimeDatabaseClient();
        var response = await client.SetAsync("Messages/message", notification);

        if (response.StatusCode == System.Net.HttpStatusCode.OK)
        {
            _logger.LogInformation("Realtime notification updated successfully.");
            return;
        }

        _logger.LogWarning("Failed to update realtime notification. StatusCode: {StatusCode}", response.StatusCode);
    }
}
