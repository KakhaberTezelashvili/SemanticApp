using Microsoft.Extensions.AI;
using Microsoft.Extensions.VectorData;

namespace RAG.CLI;

public sealed class DocumentChunk
{
    [VectorStoreKey]
    public string Id { get; set; }

    [VectorStoreData]
    public string Text { get; set; }

    [VectorStoreVector(dimensions: 1536)]
    public Embedding<float> Embedding { get; set; }
}