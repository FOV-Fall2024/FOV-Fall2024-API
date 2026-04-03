using FOV.Infrastructure.Configuration;
using FOV.Infrastructure.FCM;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace FOV.Application.Tests;

public class CloudMessagingHandlersTests
{
    [Fact]
    public async Task SendNotification_Throws_WhenTitleMissing()
    {
        var handler = CreateHandler(new FirebaseOptions
        {
            FcmProjectId = "project-id",
            FcmServiceAccountJson = "{}"
        });

        var exception = await Assert.ThrowsAsync<ArgumentException>(() => handler.SendNotification("token", string.Empty, "body"));

        Assert.Equal("title", exception.ParamName);
    }

    [Fact]
    public async Task SendNotification_Throws_WhenBodyMissing()
    {
        var handler = CreateHandler(new FirebaseOptions
        {
            FcmProjectId = "project-id",
            FcmServiceAccountJson = "{}"
        });

        var exception = await Assert.ThrowsAsync<ArgumentException>(() => handler.SendNotification("token", "title", string.Empty));

        Assert.Equal("body", exception.ParamName);
    }

    private static CloudMessagingHandlers CreateHandler(FirebaseOptions options)
    {
        return new CloudMessagingHandlers(
            Options.Create(options),
            new DefaultHttpClientFactory(),
            NullLogger<CloudMessagingHandlers>.Instance);
    }

    private sealed class DefaultHttpClientFactory : IHttpClientFactory
    {
        public HttpClient CreateClient(string name) => new();
    }
}
