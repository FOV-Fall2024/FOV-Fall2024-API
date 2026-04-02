using FireSharp.Config;
using FireSharp.Interfaces;
using FireSharp.Response;
using FOV.Infrastructure.Configuration;
using Microsoft.Extensions.Options;

namespace FOV.Infrastructure.FirebaseDB;

internal sealed class NotificationHandler
{
    private readonly FirebaseOptions _options;
    private readonly ILogger<NotificationHandler> _logger;

    public NotificationHandler(IOptions<FirebaseOptions> options, ILogger<NotificationHandler> logger)
    {
        _options = options.Value;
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
        using var client = CreateClient();
        FirebaseResponse response = await client.SetAsync("Messages/message", notification);

        if (response.StatusCode == System.Net.HttpStatusCode.OK)
        {
            _logger.LogInformation("Realtime notification updated successfully.");
            return;
        }

        _logger.LogWarning("Failed to update realtime notification. StatusCode: {StatusCode}", response.StatusCode);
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
