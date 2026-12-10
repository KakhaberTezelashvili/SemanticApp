using Microsoft.Extensions.AI;

var setup = ChatSetup.Create();
using IChatClient chatClient = setup.ChatClient;
ChatOptions chatOptions = setup.ChatOptions;

List<ChatMessage> conversationHistory =
[
    new ChatMessage(ChatRole.System, """
        When asked for a complete time zone report, call all three available time zone tools
        for the requested time zone before answering. Use the results in your answer.
        """)
];

while (true)
{
    Console.Write("You: ");
    string? prompt = Console.ReadLine();

    conversationHistory.Add(new ChatMessage(ChatRole.User, prompt));
    ChatResponse response = await chatClient.GetResponseAsync(conversationHistory, chatOptions);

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