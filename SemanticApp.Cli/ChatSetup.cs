using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using OpenAI;

internal static class ChatSetup
{
    internal static (IChatClient ChatClient, ChatOptions ChatOptions) Create()
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .AddUserSecrets<Program>()
            .Build();

        string apiKey = configuration["OpenAIKey"]!;
        string model = configuration["ModelName"]!;

        using ILoggerFactory loggerFactory = LoggerFactory.Create(builder => builder
            .AddConsole()
            .SetMinimumLevel(LogLevel.Debug));

        IChatClient chatClient = new ChatClientBuilder(
                new OpenAIClient(apiKey).GetChatClient(model).AsIChatClient())
            .UseFunctionInvocation()
            .UseLogging(loggerFactory)
            .Build();

        ChatOptions chatOptions = new()
        {
            AllowMultipleToolCalls = false,
            Tools =
            [
                AIFunctionFactory.Create(TimeZoneTools.GetCurrentTime),
                AIFunctionFactory.Create(TimeZoneTools.GetUtcOffset),
                AIFunctionFactory.Create(TimeZoneTools.IsDaylightSavingTime)
            ]
        };

        return (chatClient, chatOptions);
    }
}
