using System.Security.Claims;
using FOV.Domain.Entities.UserAggregator.Enums;
using FOV.Infrastructure.FCM;
using FOV.Infrastructure.FirebaseDB;
using FOV.Presentation.Infrastructure.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FOV.Presentation.Controllers.V1;

public class FCMTokenController : DefaultController
{
    [Authorize]
    [HttpPost("user/{userId}/token/{tokenId}")]
    public async Task<IActionResult> AddToken(Guid userId, string tokenId)
    {
        if (string.IsNullOrWhiteSpace(tokenId))
        {
            return BadRequest("Token is required.");
        }

        var currentUserId = User.FindFirstValue("UserId");
        if (!Guid.TryParse(currentUserId, out var authenticatedUserId))
        {
            return Unauthorized();
        }

        if (authenticatedUserId != userId)
        {
            return Forbid();
        }

        await FCMTokenHandler.AddFCMToken(userId, tokenId);
        return Ok();
    }

    [DevelopmentOnly]
    [Authorize(Roles = Role.Administrator)]
    [ApiExplorerSettings(IgnoreApi = true)]
    [HttpGet("test-notify")]
    public async Task<IActionResult> TestNotify()
    {
        var token = await FCMTokenHandler.GetFCMTokenByUserID(Guid.Parse("f6d88c17-ed85-4c9a-bb45-a7c02e97b038"));
        await CloudMessagingHandlers.SendNotification(token, "ccc", "ccc");

        return Ok(token);
    }

    [DevelopmentOnly]
    [Authorize(Roles = Role.Administrator)]
    [ApiExplorerSettings(IgnoreApi = true)]
    [HttpGet("test-to")]
    public async Task<IActionResult> TestToken()
    {
        string token = await FCMTokenHandler.GetFCMToken();
        return Ok(token);
    }
}
