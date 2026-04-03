using FOV.Infrastructure.Configuration;
using FOV.Infrastructure.Helpers.FirebaseHandler;
using Microsoft.Extensions.Options;

namespace FOV.Application.Tests;

public class FirebaseClientFactoryTests
{
    [Fact]
    public void CreateRealtimeDatabaseClient_Throws_WhenAuthSecretMissing()
    {
        var factory = CreateFactory(new FirebaseOptions
        {
            RealtimeDatabaseBasePath = "https://example.firebaseio.com"
        });

        var exception = Assert.Throws<InvalidOperationException>(() => factory.CreateRealtimeDatabaseClient());

        Assert.Contains("RealtimeDatabaseAuthSecret", exception.Message);
    }

    [Fact]
    public void CreateRealtimeDatabaseClient_Throws_WhenBasePathMissing()
    {
        var factory = CreateFactory(new FirebaseOptions
        {
            RealtimeDatabaseAuthSecret = "secret"
        });

        var exception = Assert.Throws<InvalidOperationException>(() => factory.CreateRealtimeDatabaseClient());

        Assert.Contains("RealtimeDatabaseBasePath", exception.Message);
    }

    private static FirebaseClientFactory CreateFactory(FirebaseOptions options)
    {
        return new FirebaseClientFactory(Options.Create(options));
    }
}
