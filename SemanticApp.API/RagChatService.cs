using CommunityToolkit.VectorData.InMemory;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.VectorData;

namespace SemanticApp.API;

public sealed class RagChatService
{
    private readonly IChatClient _chatClient;
    private readonly IEmbeddingGenerator<string, Embedding<float>> _embeddingGenerator;
    private readonly VectorStoreCollection<string, RagDocument> _documents;

    public RagChatService(IChatClient chatClient, IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator)
    {
        _chatClient = chatClient;
        _embeddingGenerator = embeddingGenerator;
        _documents = new InMemoryVectorStore().GetCollection<string, RagDocument>("documents");
    }

    public async Task StoreAsync(IEnumerable<string> documents)
    {
        foreach (var document in documents)
        {
            var embedding = await _embeddingGenerator.GenerateAsync(document);
            await _documents.UpsertAsync(new RagDocument
            {
                Id = Guid.NewGuid().ToString(),
                Text = document,
                Embedding = embedding
            });
        }
    }

    public async Task<RagChatResult> AskAsync(string question)
    {
        var embedding = await _embeddingGenerator.GenerateAsync(question);
        var chunks = new List<string>();
        await foreach (var match in _documents.SearchAsync(embedding, 2))
        {
            chunks.Add(match.Record.Text);
        }

        var context = string.Join("\n\n", chunks);
        var messages = new List<ChatMessage>
        {
            new(ChatRole.System, $"Answer using only this context. If it does not contain the answer, say you don't know.\n\nContext:\n{context}"),
            new(ChatRole.User, question)
        };
        var response = await _chatClient.GetResponseAsync(messages);
        return new RagChatResult(response, chunks);
    }
}

public sealed record RagChatResult(ChatResponse Response, IReadOnlyList<string> RetrievedChunks);

public sealed class RagDocument
{
    [VectorStoreKey]
    public string Id { get; set; } = string.Empty;

    [VectorStoreData]
    public string Text { get; set; } = string.Empty;

    [VectorStoreVector(1536)]
    public Embedding<float> Embedding { get; set; } = null!;
}
