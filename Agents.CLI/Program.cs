using Agents.CLI;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

var model = "gpt-4o-mini";
var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");

var provider = new OpenAIClient(apiKey);
var chatClient = provider.GetChatClient(model).AsIChatClient();

var ragProvider = new RagProvider();

var alfredo = new ChatClientAgent(
    chatClient: chatClient,
    options: new ChatClientAgentOptions()
    {
        Name = "Alfredo",
        AIContextProviders = [ragProvider],

        ChatOptions = new ChatOptions()
        {
            Instructions = "You are a helpful assistant."
        }
    });

var session = await alfredo.CreateSessionAsync();

while (true)
{
    Console.Write("\nYou: ");

    var userPrompt = Console.ReadLine()!;

    var response = await alfredo.RunAsync(userPrompt, session);

    Console.WriteLine($"\nAgent: {response.Text}");
}