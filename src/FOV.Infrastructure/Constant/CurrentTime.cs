namespace FOV.Infrastructure.Constant;

public interface ICurrentTime
{
    DateTimeOffset UtcNow { get; }
    DateTimeOffset LocalNow { get; }
    DateOnly LocalToday { get; }
}

public sealed class CurrentTime : ICurrentTime
{
    private static readonly TimeZoneInfo VietnamTimeZone = ResolveVietnamTimeZone();

    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;

    public DateTimeOffset LocalNow => TimeZoneInfo.ConvertTime(UtcNow, VietnamTimeZone);

    public DateOnly LocalToday => DateOnly.FromDateTime(LocalNow.DateTime);

    private static TimeZoneInfo ResolveVietnamTimeZone()
    {
        var candidateIds = new[]
        {
            "SE Asia Standard Time",
            "Asia/Ho_Chi_Minh",
            "Asia/Bangkok"
        };

        foreach (var id in candidateIds)
        {
            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById(id);
            }
            catch (TimeZoneNotFoundException)
            {
            }
            catch (InvalidTimeZoneException)
            {
            }
        }

        return TimeZoneInfo.Utc;
    }
}
