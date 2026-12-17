using CommunityToolkit.VectorData.InMemory;
using Microsoft.Extensions.AI;
using OpenAI;
using RAG.CLI;

var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
var chatModel = "gpt-4o-mini";
var embeddingModel = "text-embedding-3-small";

var provider = new OpenAIClient(apiKey);

var embeddingGenerator = provider.GetEmbeddingClient(embeddingModel).AsIEmbeddingGenerator();
var chatClient = provider.GetChatClient(chatModel).AsIChatClient();

var vectorStore = new InMemoryVectorStore();
var collection = vectorStore.GetCollection<string, DocumentChunk>("documents");
await collection.EnsureCollectionExistsAsync();

// create data, this can be coming from any source, such as a database, file, or API
var documents = new List<string>
{
    "At the fictional company Northstar, employees receive 25 days of paid vacation each year.",
    "Northstar employees can work remotely up to three days per week with their manager's approval.",
    "Northstar provides each employee with an annual learning budget of $1,200 for courses and conferences.",
    "Northstar's standard working hours are 9:00 AM to 5:00 PM, Monday through Friday.",
    "Northstar employees should report IT security incidents to security@northstar.example immediately.",
    "Northstar offers 16 weeks of paid parental leave to eligible employees.",
    "Northstar employees can request new equipment through the IT help desk portal.",
    "Northstar's headquarters are in Seattle, and its London office opens at 8:30 AM local time."
};

foreach (var document in documents)
{
    var embedding = await embeddingGenerator.GenerateAsync(document);

    var record = new DocumentChunk
    {
        Id = Guid.NewGuid().ToString(),
        Text = document,
        Embedding = embedding
    };

    await collection.UpsertAsync(record);
}

var userPrompt = Console.ReadLine();
var promptEmbedding = await embeddingGenerator!.GenerateAsync(userPrompt);

var relevantRecords = new List<string>();

await foreach (var item in collection.SearchAsync(promptEmbedding, 3))
{
    relevantRecords.Add(item.Record.Text);
}

var context = string.Join("\n", relevantRecords);

var prompt = $"""
You are an assistant that answers questions about the fictional company Northstar.
Answer the question using only the information in the context below.
If the context does not contain the answer, say that you don't have enough information instead of guessing.

Context:
{context}

Question:
{userPrompt}
""";

var response = await chatClient.GetResponseAsync(prompt);

Console.WriteLine(response.Text);
Console.ReadLine();