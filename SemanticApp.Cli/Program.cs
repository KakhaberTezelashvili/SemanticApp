using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using OpenAI;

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

using IChatClient chatClient = new OpenAIClient(apiKey)
    .GetChatClient(model)
    .AsIChatClient();

List<ChatMessage> conversationHistory = [];

while (true)
{
    Console.Write("You: ");
    string? prompt = Console.ReadLine();

    conversationHistory.Add(new ChatMessage(ChatRole.User, prompt));
    ChatResponse response = await chatClient.GetResponseAsync(conversationHistory);

    var conversation = response.Messages.ToList();
    conversationHistory.AddRange(conversation);

    // This is latest text from LLM
    var text = response.Text;

    // Unique per response, useful for logging and debugging
    var responseID = response.ResponseId;

    // Some models support statefull conversations, in that case we don't need to pass the whole conversation history.
    // We can use this value instead
    var conversationID = response.ConversationId;

    // The model identifier, the same as in setup stage
    var modelId = response.ModelId;

    // Token spending info PER response. Usefull for cost management.
    var usage = response.Usage;

    // This is not bound to specific properties, we can use it to set our custom properties per response.
    // For example cost calculation in USD or anything
    var additionalDetails = response.AdditionalProperties;

    Console.WriteLine($"Assistant: {text}");
}