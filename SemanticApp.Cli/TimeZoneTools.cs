using System.ComponentModel;

internal static class TimeZoneTools
{
    [Description("Gets the current date and time for a given time zone.")]
    internal static string GetCurrentTime([Description("IANA or Windows time zone id, e.g. 'UTC' or 'Europe/London'")] string timeZoneId = "UTC")
    {
        Console.WriteLine($"[Tool call] GetCurrentTime(timeZoneId: {timeZoneId})");
        TimeZoneInfo zone = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
        return TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, zone).ToString("f");
    }

    [Description("Gets the current UTC offset for a given time zone, including daylight saving time.")]
    internal static string GetUtcOffset([Description("IANA or Windows time zone id, e.g. 'UTC' or 'Europe/London'")] string timeZoneId = "UTC")
    {
        Console.WriteLine($"[Tool call] GetUtcOffset(timeZoneId: {timeZoneId})");
        TimeZoneInfo zone = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
        TimeSpan offset = zone.GetUtcOffset(DateTimeOffset.UtcNow);
        string sign = offset < TimeSpan.Zero ? "-" : "+";
        return $"UTC{sign}{offset.Duration():hh\\:mm}";
    }

    [Description("Checks whether daylight saving time is currently in effect for a given time zone.")]
    internal static bool IsDaylightSavingTime([Description("IANA or Windows time zone id, e.g. 'UTC' or 'Europe/London'")] string timeZoneId = "UTC")
    {
        Console.WriteLine($"[Tool call] IsDaylightSavingTime(timeZoneId: {timeZoneId})");
        TimeZoneInfo zone = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
        return zone.IsDaylightSavingTime(DateTimeOffset.UtcNow);
    }
}
