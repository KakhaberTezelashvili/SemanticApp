using CommunityToolkit.VectorData.InMemory;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DataIngestion;
using Microsoft.Extensions.DataIngestion.Chunkers;
using Microsoft.Extensions.Logging;
using Microsoft.ML.Tokenizers;
using OpenAI;
using RAG.CLI;

// TODO: improve pipeline with open telemetry

var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
var chatModel = "gpt-4o";
var embeddingModel = "text-embedding-3-small";

var provider = new OpenAIClient(apiKey);

var embeddingGenerator = provider.GetEmbeddingClient(embeddingModel).AsIEmbeddingGenerator();
var chatClient = provider.GetChatClient(chatModel).AsIChatClient();

var vectorStore = new InMemoryVectorStore();
var collection = vectorStore.GetCollection<string, DocumentChunk>("documents");
await collection.EnsureCollectionExistsAsync();

// Order preserved
var reader = GetReader();
var chunker = GetChunker(chatModel, embeddingGenerator);
var writer = new Writer(collection, embeddingGenerator);

var enricherOptions = new EnricherOptions(chatClient)
{
    // Send one chunk per request. The default batch size (20) makes the model
    // return a different number of results than chunks sent, and the batch is dropped.
    BatchSize = 1,
    // Deterministic output keeps the structured JSON (string arrays) consistent for the enrichers.
    ChatOptions = new ChatOptions { Temperature = 0 },
    LoggerFactory = LoggerFactory.Create(builder => builder.AddConsole())
};

using var pipeline = new IngestionPipeline<string>(
    reader: reader,
    chunker: chunker,
    writer: writer)
{
    ChunkProcessors =
    {
        new SummaryEnricher(enricherOptions, maxWordCount: 20),

        //new KeywordEnricher(enricherOptions,[],20)
    }
};

var documentsPath = new DirectoryInfo(Path.Combine(AppContext.BaseDirectory, "Company Documents"));
await foreach (var result in pipeline.ProcessAsync(documentsPath, "*.md", SearchOption.TopDirectoryOnly))
{
    if (!result.Succeeded)
    {
        throw new InvalidOperationException($"Failed to index document '{result.DocumentId}'.", result.Exception);
    }
}

var userPrompt = Console.ReadLine()!;
var promptEmbedding = await embeddingGenerator!.GenerateAsync(userPrompt);

var candidates = new List<string>();

// Retrieve more candidates than needed, then rerank them down to the best 3
// Vector search uses similarity check
// Re-ranking uses relevance to the question
await foreach (var item in collection.SearchAsync(promptEmbedding, 10))
{
    candidates.Add(item.Record.Text);
}

var relevantRecords = await RerankCandidatesAsync(chatClient, userPrompt, candidates);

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

static async Task<List<string>> RerankCandidatesAsync(IChatClient chatClient, string userPrompt, List<string> candidates)
{
    var numberedCandidates = string.Join("\n\n", candidates.Select((text, i) => $"[{i}] {text}"));

    var prompt = $"""
    Question: {userPrompt}

    Chunks:
    {numberedCandidates}

    Return the numbers of the 3 chunks that best answer the question, best first.
    """;

    var response = await chatClient.GetResponseAsync<int[]>(prompt);
    var indices = response.Result;

    var result = indices
        .Where(index => index >= 0 && index < candidates.Count) // defensive check
        .Distinct() // normalize in case the model returns duplicates
        .Take(3)    // normalize in case the model returns more than 3
        .Select(index => candidates[index])
        .ToList();

    return result;
}

static HeaderChunker GetChunker(string chatModel, IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator)
{
    // NOTE: Whichever strategy you choose,
    // remember, each chunk is individual record in vector store.

    // Used to measure text into tokens
    var tokenizer = TiktokenTokenizer.CreateForModel(chatModel);

    // HeaderChunker - creates chunks by headings
    // Use it for well-structured docs with clear headings.
    var headerChunker = new HeaderChunker(new IngestionChunkerOptions(tokenizer));

    // DocumentChunker - creates chunks by token size
    // Use for unstructured text
    var documentTokenChunker = new DocumentTokenChunker(new IngestionChunkerOptions(tokenizer));

    // SemanticSimilarityChunker - creates chunks by meaning (semantic similarity)
    // that's why it needs embedding generator
    // Use for long text with no headings. Slower and costs more.
    var semanticSimilarityChunker = new SemanticSimilarityChunker(embeddingGenerator, new IngestionChunkerOptions(tokenizer));

    // SectionChunker - creates chunks by document sections (e.g., sections/pages)
    // Use when each document sections stand on its own: forms, page-based reports.
    var sectionChunker = new SectionChunker(new IngestionChunkerOptions(tokenizer));

    return headerChunker;
}

static MarkdownReader GetReader()
{
    // Reads Markdown (.md) files
    var markDownReader = new MarkdownReader();

    // Runs the local python tool to convert a file (PDF, Word, etc.) into Markdown and read
    var markItDownReader = new MarkItDownReader();

    // Calls MCP server to convert a file (PDF, Word, etc.) into Markdown and read
    // NOTE: You need to set up MCP server and provide the URL here
    var markItDownMcpReader = new MarkItDownMcpReader(new Uri("http://127.0.0.1:3001"));

    // In case we need more customization, we can implement our own reader
    // MyCustomReader : IngestionDocumentReader {}
    // override ReadAsync(...)

    return markDownReader;
}