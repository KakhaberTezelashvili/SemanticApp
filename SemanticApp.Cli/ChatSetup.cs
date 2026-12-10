using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using OpenAI;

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
