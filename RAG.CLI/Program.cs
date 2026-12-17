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

var path = Path.Combine(AppContext.BaseDirectory, "Company Documents");
var pattern = "*.md";

// The problem here is that we grab the whole 100 page file
// and embed it as one chunk. We should split it into smaller chunks to get better results.

var files = Directory.GetFiles(path, pattern).ToList();

foreach (var file in files)
{
    var fileText = File.ReadAllText(file);
    var embedding = await embeddingGenerator.GenerateAsync(fileText);

    var chunk = new DocumentChunk
    {
        Id = Guid.NewGuid().ToString(),
        Text = fileText,
        Embedding = embedding
    };

    await collection.UpsertAsync(chunk);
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
You are an assistant that answers questions about the company policy.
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