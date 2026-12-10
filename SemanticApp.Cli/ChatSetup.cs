using Microsoft.Extensions.AI;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using OpenAI;

// Caching saves an answer and reuses it when the exact same request comes again, which
// avoids wasting tokens.

// 1. For conversations: not very useful, because the history grows and every request is different.
// 2. One-time user inputs that repeat (like translating labels): very useful, saving time and money.

internal static class ChatSetup
{
    internal static (IChatClient ChatClient, ChatOptions ChatOptions) Create()
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .AddUserSecrets<Program>()
            .Build();

        string apiKey = configuration["OpenAIKey"]
            ?? Environment.GetEnvironmentVariable("OPENAI_API_KEY")
            ?? throw new InvalidOperationException(
                "Set OpenAIKey with user-secrets or provide the OPENAI_API_KEY environment variable.");

        string model = configuration["ModelName"]
            ?? Environment.GetEnvironmentVariable("OPENAI_MODEL")
            ?? "gpt-4.1-mini";

        IChatClient chatClient = new ChatClientBuilder(
                new OpenAIClient(apiKey).GetChatClient(model).AsIChatClient())
            .UseDistributedCache(new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions())))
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
