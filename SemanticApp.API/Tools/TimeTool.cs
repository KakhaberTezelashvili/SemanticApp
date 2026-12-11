using Microsoft.Extensions.AI;

namespace SemanticApp.API.Tools;

public static class TimeTool
{
    public static AIFunction CreateGetCurrentTimeTool() =>
        AIFunctionFactory.Create(
            () => TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, TimeZoneInfo.Local).ToString("yyyy-MM-dd HH:mm:ss zzz"),
            name: "get_current_time",
            description: "Gets the current date and time in the user's local time zone.");
}
