namespace VMFRAM.Domain.Common;

/// <summary>
/// Project-wide single source of truth for Indian Standard Time (IST - UTC+05:30).
/// Strictly replaces all UTC and local system times across the entire VMFRAM project.
/// </summary>
public static class IstClock
{
    public static readonly TimeSpan IstOffset = TimeSpan.FromHours(5.5); // UTC+05:30

    public static readonly TimeZoneInfo TimeZone = GetIstTimeZone();

    private static TimeZoneInfo GetIstTimeZone()
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
        }
        catch
        {
            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById("Asia/Kolkata");
            }
            catch
            {
                return TimeZoneInfo.CreateCustomTimeZone(
                    "IST",
                    IstOffset,
                    "India Standard Time",
                    "India Standard Time");
            }
        }
    }

    /// <summary>
    /// Current DateTimeOffset in Indian Standard Time (Offset = +05:30)
    /// </summary>
    public static DateTimeOffset Now => DateTimeOffset.UtcNow.ToOffset(IstOffset);

    /// <summary>
    /// Current DateTime in Indian Standard Time
    /// </summary>
    public static DateTime DateTimeNow => DateTime.SpecifyKind(DateTime.UtcNow.Add(IstOffset), DateTimeKind.Unspecified);

    /// <summary>
    /// Current Date in Indian Standard Time (Midnight IST)
    /// </summary>
    public static DateTime Today => DateTime.SpecifyKind(DateTimeNow.Date, DateTimeKind.Unspecified);

    /// <summary>
    /// Start of today in Indian Standard Time (00:00:00 IST)
    /// </summary>
    public static DateTimeOffset TodayStart => new DateTimeOffset(Today, IstOffset);

    /// <summary>
    /// Converts any DateTimeOffset to IST with +05:30 offset
    /// </summary>
    public static DateTimeOffset ToIst(this DateTimeOffset dto) => dto.ToOffset(IstOffset);

    /// <summary>
    /// Converts a DateTime into an IST DateTimeOffset
    /// </summary>
    public static DateTimeOffset ToIst(this DateTime dt)
    {
        if (dt.Kind == DateTimeKind.Utc)
        {
            return new DateTimeOffset(dt, TimeSpan.Zero).ToOffset(IstOffset);
        }
        var unspecified = DateTime.SpecifyKind(dt, DateTimeKind.Unspecified);
        return new DateTimeOffset(unspecified, IstOffset);
    }
}
