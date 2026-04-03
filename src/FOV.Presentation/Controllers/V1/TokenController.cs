using FOV.Infrastructure.FCM;
using FOV.Infrastructure.FirebaseDB;
using Microsoft.AspNetCore.Mvc;

namespace FOV.Presentation.Controllers.V1;

public class FCMTokenController : DefaultController
{
    private readonly FCMTokenHandler _fcmTokenHandler;
    private readonly CloudMessagingHandlers _cloudMessagingHandlers;

    public FCMTokenController(FCMTokenHandler fcmTokenHandler, CloudMessagingHandlers cloudMessagingHandlers)
    {
        _fcmTokenHandler = fcmTokenHandler;
        _cloudMessagingHandlers = cloudMessagingHandlers;
    }

    [HttpPost("user/{userId}/token/{tokenId}")]
    public async Task<IActionResult> AddToken(Guid userId, string tokenId, CancellationToken cancellationToken)
    {
        await _fcmTokenHandler.AddFCMToken(userId, tokenId, cancellationToken);
        return Ok();
    }

    [HttpGet("test-notify")]
    public async Task<IActionResult> TestNotify(CancellationToken cancellationToken)
    {
        var token = await _fcmTokenHandler.GetFCMTokenByUserID(Guid.Parse("f6d88c17-ed85-4c9a-bb45-a7c02e97b038"), cancellationToken);
        if (string.IsNullOrWhiteSpace(token))
        {
            return NotFound(new { message = "FCM token not found." });
        }

        await _cloudMessagingHandlers.SendNotification(token, "ccc", "ccc", cancellationToken);

        return Ok(token);
    }

    [HttpGet("test-to")]
    public async Task<IActionResult> TestToken(CancellationToken cancellationToken)
    {
        string? token = await _fcmTokenHandler.GetFCMToken(cancellationToken: cancellationToken);
        return Ok(token);
    }
}
