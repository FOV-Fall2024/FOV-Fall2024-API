using System.Net;
using System.Net.Http.Headers;
using System.Text;
using FOV.Infrastructure.Configuration;
using Google.Apis.Auth.OAuth2;
using Microsoft.Extensions.Options;

namespace FOV.Infrastructure.FCM;

public sealed class CloudMessagingHandlers
{
    private readonly FirebaseOptions _options;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<CloudMessagingHandlers> _logger;

    public CloudMessagingHandlers(
        IOptions<FirebaseOptions> options,
        IHttpClientFactory httpClientFactory,
        ILogger<CloudMessagingHandlers> logger)
    {
        _options = options.Value;
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public async Task<string> TakeToken(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (string.IsNullOrWhiteSpace(_options.FcmServiceAccountJson))
        {
            throw new InvalidOperationException("Firebase:FcmServiceAccountJson is not configured.");
        }

        byte[] byteArray = Encoding.UTF8.GetBytes(_options.FcmServiceAccountJson);
        using MemoryStream stream = new(byteArray);

        GoogleCredential credential = GoogleCredential
            .FromStream(stream)
            .CreateScoped("https://www.googleapis.com/auth/firebase.messaging");

        return await credential.UnderlyingCredential.GetAccessTokenForRequestAsync();
    }

    public async Task SendNotification(string token, string title, string body, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (string.IsNullOrWhiteSpace(token))
        {
            throw new ArgumentException("Notification token is required.", nameof(token));
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Notification title is required.", nameof(title));
        }

        if (string.IsNullOrWhiteSpace(body))
        {
            throw new ArgumentException("Notification body is required.", nameof(body));
        }

        if (string.IsNullOrWhiteSpace(_options.FcmProjectId))
        {
            throw new InvalidOperationException("Firebase:FcmProjectId is not configured.");
        }

        using var httpClient = _httpClientFactory.CreateClient(nameof(CloudMessagingHandlers));
        var accessToken = await TakeToken(cancellationToken);

        var payload = $$"""
        {
          "message": {
            "token": "{{token}}",
            "notification": {
              "title": "{{title}}",
              "body": "{{body}}"
            }
          }
        }
        """;

        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            $"https://fcm.googleapis.com/v1/projects/{_options.FcmProjectId}/messages:send")
        {
            Content = new StringContent(payload, Encoding.UTF8, "application/json")
        };

        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        HttpResponseMessage responseMessage = await httpClient.SendAsync(request, cancellationToken);
        string responseBody = await responseMessage.Content.ReadAsStringAsync(cancellationToken);

        if (responseMessage.IsSuccessStatusCode)
        {
            _logger.LogInformation("Notification sent successfully.");
            return;
        }

        if (responseMessage.StatusCode is HttpStatusCode.BadRequest or HttpStatusCode.NotFound)
        {
            _logger.LogWarning(
                "Failed to send notification due to invalid payload or token. Status: {StatusCode}, Response: {Response}",
                responseMessage.StatusCode,
                responseBody);
            return;
        }

        _logger.LogError(
            "Failed to send notification. Status: {StatusCode}, Response: {Response}",
            responseMessage.StatusCode,
            responseBody);

        responseMessage.EnsureSuccessStatusCode();
    }
}
