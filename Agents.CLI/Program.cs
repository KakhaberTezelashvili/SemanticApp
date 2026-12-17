using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

var model = "gpt-4o-mini";
var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");

var provider = new OpenAIClient(apiKey);
var chatClient = provider.GetChatClient(model).AsIChatClient();

var alfredo = new ChatClientAgent(
    chatClient: chatClient,
    options: new ChatClientAgentOptions()
    {
        Name = "Alfredo",
        ChatOptions = new ChatOptions()
        {
            Instructions = "You are a helpful assistant.",
        }
    });

while (true)
{
    Console.Write("\nYou: ");

    var userPrompt = Console.ReadLine()!;

    var response = await alfredo.RunAsync(userPrompt);

    Console.WriteLine($"\nAgent: {response.Text}");
}