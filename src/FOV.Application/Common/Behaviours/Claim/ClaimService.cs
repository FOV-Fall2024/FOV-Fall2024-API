using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace FOV.Application.Common.Behaviours.Claim;

public class ClaimService : IClaimService
{
    public ClaimService(IHttpContextAccessor httpContextAccessor)
    {
        var user = httpContextAccessor.HttpContext?.User;

        IsAuthenticated = user?.Identity?.IsAuthenticated ?? false;

        var id = user?.FindFirstValue("UserId");
        UserId = Guid.TryParse(id, out var parsedUserId) ? parsedUserId : Guid.Empty;

        UserRole = user?.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

        var restaurantId = user?.FindFirstValue("RestaurantId");
        RestaurantId = Guid.TryParse(restaurantId, out var parsedRestaurantId)
            ? parsedRestaurantId
            : Guid.Empty;
    }

    public Guid UserId { get; }

    public string UserRole { get; }

    public Guid RestaurantId { get; }

    public bool IsAuthenticated { get; }
}
