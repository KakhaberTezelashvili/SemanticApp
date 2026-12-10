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

    Console.WriteLine($"Assistant: {response.Text}");
}