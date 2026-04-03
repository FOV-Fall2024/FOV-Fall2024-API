namespace FOV.Domain.Entities.UserAggregator.Enums;

public static class Role
{
    public const string Administrator = nameof(Administrator);
    public const string Chef = nameof(Chef);
    public const string Manager = nameof(Manager);
    public const string Waiter = nameof(Waiter);
    public const string HeadChef = nameof(HeadChef);

    public const string Management = Administrator + "," + Manager;
    public const string Operations = Waiter + "," + Chef + "," + HeadChef + "," + Manager + "," + Administrator;
}
