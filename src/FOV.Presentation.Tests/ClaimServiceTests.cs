using System.Security.Claims;
using FOV.Application.Common.Behaviours.Claim;
using FOV.Domain.Entities.UserAggregator.Enums;
using Microsoft.AspNetCore.Http;
using Xunit;

namespace FOV.Presentation.Tests;

public class ClaimServiceTests
{
    [Fact]
    public void Constructor_WithoutAuthenticatedUser_UsesSafeDefaults()
    {
        var accessor = new HttpContextAccessor
        {
            HttpContext = new DefaultHttpContext()
        };

        var sut = new ClaimService(accessor);

        Assert.False(sut.IsAuthenticated);
        Assert.Equal(Guid.Empty, sut.UserId);
        Assert.Equal(string.Empty, sut.UserRole);
        Assert.Equal(Guid.Empty, sut.RestaurantId);
    }

    [Fact]
    public void Constructor_WithClaims_ParsesAuthenticatedContext()
    {
        var userId = Guid.NewGuid();
        var restaurantId = Guid.NewGuid();

        var claims = new[]
        {
            new Claim("UserId", userId.ToString()),
            new Claim("RestaurantId", restaurantId.ToString()),
            new Claim(ClaimTypes.Role, Role.Manager)
        };

        var identity = new ClaimsIdentity(claims, authenticationType: "Test");
        var accessor = new HttpContextAccessor
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(identity)
            }
        };

        var sut = new ClaimService(accessor);

        Assert.True(sut.IsAuthenticated);
        Assert.Equal(userId, sut.UserId);
        Assert.Equal(Role.Manager, sut.UserRole);
        Assert.Equal(restaurantId, sut.RestaurantId);
    }
}
