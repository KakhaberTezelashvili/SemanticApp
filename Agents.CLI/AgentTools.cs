using System.ComponentModel;

namespace Agents.CLI;

static class AgentTools
{
    [Description("Gets the current date and time. Use when the user asks what time is it.")]
    public static string GetCurrentTime()
    {
        return DateTime.Now.ToString("dddd, yyyy-MM-dd HH:mm:ss");
    }

    [Description("Gets the weather for a city. Use when the user asks about the weather.")]
    public static string GetWeather([Description("The city name, e.g. Paris")] string city)
    {
        return $"The weather in {city} is sunny, 22°C.";
    }
}