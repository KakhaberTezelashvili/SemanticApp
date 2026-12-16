using System.Text.Json;
using Agents.CLI;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

var model = "gpt-4o-mini";
var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");

var provider = new OpenAIClient(apiKey);
var chatClient = provider.GetChatClient(model).AsIChatClient();

var skillProvider = new AgentSkillsProvider(skillPath: Path.Combine(AppContext.BaseDirectory, "Skills"));

var alfredo = new ChatClientAgent(
    chatClient: chatClient,
    options: new ChatClientAgentOptions()
    {
        Name = "Alfredo",
        ChatHistoryProvider = new InMemoryChatHistoryProvider(),
        Description = "You are a helpful agent that can answer questions and provide information.",
        AIContextProviders = [skillProvider],

        ChatOptions = new ChatOptions()
        {
            Instructions = "You are helpful Agent",
            Tools = [AIFunctionFactory.Create(AgentTools.GetCurrentTime)]
        }
    });

var session = await alfredo.CreateSessionAsync();

while (true)
{
    Console.Write("\nYou: ");

    var userPrompt = Console.ReadLine()!;

    var response = await alfredo.RunAsync(userPrompt, session);

    // check if response contains any tool approval requests
    var approvalRequests = response.Messages
        .SelectMany(m => m.Contents)
        .OfType<ToolApprovalRequestContent>()
        .ToList();

    while (approvalRequests.Any())
    {
        // contains tool approval results
        var toolApprovalResults = new List<AIContent>();

        foreach (var approvalRequest in approvalRequests)
        {
            var functionCall = approvalRequest.ToolCall as FunctionCallContent;

            Console.WriteLine($"Approval required for tool: {functionCall!.Name}");
            Console.WriteLine($"Arguments: {JsonSerializer.Serialize(functionCall.Arguments)}");

            Console.Write("Approve this call? (y/n): ");

            var approved = Console.ReadLine()?.Trim().Equals("y", StringComparison.OrdinalIgnoreCase) == true;
            var approvalResponse = approvalRequest.CreateResponse(approved);

            toolApprovalResults.Add(approvalResponse);
        }

        // after we have collected all approval responses, send them back to the agent in a single message
        response = await alfredo.RunAsync(new ChatMessage(ChatRole.User, toolApprovalResults), session);

        // note, our response might potentially generate additional approval requests,
        // so we need to check again
        approvalRequests = response.Messages
            .SelectMany(m => m.Contents)
            .OfType<ToolApprovalRequestContent>()
            .ToList();
    }

    Console.WriteLine($"\nAgent: {response.Text}");
}