using System.Text.Json;
using Agents.CLI;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

var model = "gpt-4o-mini";
var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");

var provider = new OpenAIClient(apiKey);
var chatClient = provider.GetChatClient(model).AsIChatClient();

var skillsProvider = new AgentSkillsProvider(Path.Combine(AppContext.BaseDirectory, "Skills"));

var alfredo = new ChatClientAgent(
    chatClient: chatClient,
    options: new ChatClientAgentOptions()
    {
        Name = "Alfredo",
        ChatHistoryProvider = new InMemoryChatHistoryProvider(),
        Description = "You are a helpful agent that can answer questions and provide information.",
        AIContextProviders = [skillsProvider],

        ChatOptions = new ChatOptions()
        {
            Instructions = "You are helpful Agent",
            Tools = [
                AIFunctionFactory.Create(AgentTools.GetCurrentTime),
                AIFunctionFactory.Create(AgentTools.GetWeather)
            ]
        }
    });

var session = await alfredo.CreateSessionAsync();

while (true)
{
    Console.Write("\nYou: ");

    var userPrompt = Console.ReadLine()!;

    var response = await alfredo.RunAsync(userPrompt, session);

    // Check if response contains approval request
    var approvalRequests = response.Messages
        .SelectMany(m => m.Contents)
        .OfType<ToolApprovalRequestContent>()
        .ToList();

    // we can have multiple approval requests,
    // so we need ask user for approval one by one
    while (approvalRequests.Any())
    {
        var approvalResults = new List<AIContent>();

        foreach (var approvalRequest in approvalRequests)
        {
            Console.WriteLine("\nTool call requires approval:");

            if (approvalRequest.ToolCall is FunctionCallContent functionCall)
            {
                Console.WriteLine($"  Tool: {functionCall.Name}");
                Console.WriteLine("   Arguments: " + JsonSerializer.Serialize(functionCall.Arguments));
            }
            else
            {
                Console.WriteLine($"  Call details: {approvalRequest.ToolCall}");
            }

            Console.Write("Approve this call? (y/n): ");
            bool approved = Console.ReadLine()?.Trim().Equals("y", StringComparison.OrdinalIgnoreCase) == true;

            // after need to store each confirmation in memory and send it to agent as additional message
            approvalResults.Add(approvalRequest.CreateResponse(approved));
        }

        // Send results in a single message and let it  finish it's answer
        response = await alfredo.RunAsync(new ChatMessage(ChatRole.User, approvalResults), session);

        approvalRequests = response.Messages
            .SelectMany(m => m.Contents)
            .OfType<ToolApprovalRequestContent>()
            .ToList();
    }

    Console.WriteLine($"\nAgent: {response.Text}");
}