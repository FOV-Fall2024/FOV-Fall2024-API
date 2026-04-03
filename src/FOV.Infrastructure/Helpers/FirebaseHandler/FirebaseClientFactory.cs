using FireSharp.Config;
using FireSharp.Interfaces;
using FOV.Infrastructure.Configuration;
using Microsoft.Extensions.Options;

namespace FOV.Infrastructure.Helpers.FirebaseHandler;

public sealed class FirebaseClientFactory
{
    private readonly FirebaseOptions _options;

    public FirebaseClientFactory(IOptions<FirebaseOptions> options)
    {
        _options = options.Value;
    }

    public IFirebaseClient CreateRealtimeDatabaseClient()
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

        return new FireSharp.FirebaseClient(config)
            ?? throw new InvalidOperationException("Unable to initialize Firebase Realtime Database client.");
    }
}
