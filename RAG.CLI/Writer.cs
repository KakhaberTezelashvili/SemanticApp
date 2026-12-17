using Microsoft.Extensions.AI;
using Microsoft.Extensions.DataIngestion;
using Microsoft.Extensions.VectorData;

namespace RAG.CLI;

public sealed class Writer : IngestionChunkWriter<string>
{
    private readonly VectorStoreCollection<string, DocumentChunk> _collection;
    private readonly IEmbeddingGenerator<string, Embedding<float>> _embeddingGenerator;

    public Writer(VectorStoreCollection<string, DocumentChunk> collection,
                  IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator)
    {
        _collection = collection;
        _embeddingGenerator = embeddingGenerator;
    }

    public override async Task WriteAsync(IAsyncEnumerable<IngestionChunk<string>> chunks, CancellationToken cancellationToken = default)
    {
        await foreach (var chunk in chunks.WithCancellation(cancellationToken))
        {
            var embedding = await _embeddingGenerator.GenerateAsync(chunk.Content, cancellationToken: cancellationToken);

            var record = new DocumentChunk
            {
                Id = Guid.NewGuid().ToString(),
                Text = chunk.Content,
                Embedding = embedding
            };

            await _collection.UpsertAsync(record, cancellationToken);
        }
    }
}
