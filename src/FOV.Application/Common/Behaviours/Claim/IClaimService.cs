namespace FOV.Application.Common.Behaviours.Claim;

public interface IClaimService
{
    Guid UserId { get; }

    string UserRole { get; }

    Guid RestaurantId { get; }

    bool IsAuthenticated { get; }
}
