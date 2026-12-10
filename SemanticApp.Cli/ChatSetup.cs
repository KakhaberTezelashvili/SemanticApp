using Microsoft.Extensions.AI;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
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

        IChatClient chatClient = new ChatClientBuilder(
                new OpenAIClient(apiKey).GetChatClient(model).AsIChatClient())
            .UseFunctionInvocation(configure: x => x.MaximumIterationsPerRequest = 3)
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
