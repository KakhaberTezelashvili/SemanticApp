using Microsoft.Extensions.AI;
using Agents.CLI;
using OpenAI;

var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
var modelName = "gpt-4o-mini";

var provider = new OpenAIClient(apiKey);
var chatClient = provider.GetChatClient(modelName).AsIChatClient();

var agent = chatClient.AsAIAgent(instructions: "You are a helpful assistant.",
                                 name: "Helper Agent",
                                 description: "This agent is designed to help",
                                 tools: [AIFunctionFactory.Create(AgentTools.GetCurrentTime),
                                         AIFunctionFactory.Create(AgentTools.GetWeather)]);

var history = new List<ChatMessage>();

while (true)
{
    Console.Write("\nYou: ");
    var input = Console.ReadLine();

    history.Add(new ChatMessage(ChatRole.User, input));

    var response = await agent.RunAsync(history);

    history.AddRange(response.Messages);

    Console.WriteLine($"\nAgent: {response.Text}");
}