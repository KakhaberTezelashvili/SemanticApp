using Microsoft.Extensions.AI;
using Microsoft.Extensions.DataIngestion;
using Microsoft.Extensions.VectorData;

namespace RAG.CLI;

public class Writer : IngestionChunkWriter<string>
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
            // Combine the chunk content with metadata produced by enrichers
            var chunkText = chunk.Content;

            if (chunk.HasMetadata)
            {
                // Append chunk summary
                if (chunk.Metadata.TryGetValue("summary", out var summary))
                {
                    chunkText += $"\nSummary: {summary}";
                }

                // Append chunk keywords
                if (chunk.Metadata.TryGetValue("keywords", out var value) && value is IEnumerable<string> keywords)
                {
                    chunkText += $"\nKeywords: {string.Join(", ", keywords)}";
                }
            }

            // generate embedding from the enriched chunk
            var embedding = await _embeddingGenerator.GenerateAsync(chunkText, cancellationToken: cancellationToken);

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