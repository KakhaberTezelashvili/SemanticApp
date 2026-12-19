using Microsoft.Extensions.AI;
using Microsoft.Extensions.AI.Evaluation;
using Microsoft.Extensions.AI.Evaluation.Quality;
using Microsoft.Extensions.DependencyInjection;
using OpenAI;
using SemanticApp.API;

namespace AITest;

// Testing RAG search is super simple, just expose search results
// and evaluate them with the RetrievalEvaluator and GroundednessEvaluator.
public class RAGChatClientTests : IClassFixture<SemanticAppFixture>
{
    private const double ConfidenceThreshold = 4;
    private readonly SemanticAppFixture _fixture;

    private readonly RagChatService _ragService;

    public RAGChatClientTests(SemanticAppFixture fixture)
    {
        _fixture = fixture;
        var chatClient = _fixture.Services.GetRequiredService<IChatClient>();

        var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
        var embeddings = new OpenAIClient(apiKey).GetEmbeddingClient("text-embedding-3-small").AsIEmbeddingGenerator();

        _ragService = new RagChatService(chatClient, embeddings);
    }

    private const string Question = "How many paid vacation days do employees receive each year?";

    [Fact]
    public async Task Evaluate_RagSearch()
    {
        // store prior to evaluation
        await _ragService.StoreAsync([
            "Employees receive 20 days of paid vacation each year.",
            "Employees can work remotely two days per week.",
            "The office opens at 9 a.m. on weekdays."
        ]);

        var ragResult = await _ragService.AskAsync(Question);
        var searchResult = string.Join("\n\n", ragResult.RetrievedChunks);

        // evaluates how relevant the retrieved chunks is to the question and answer.
        var evaluator = new RetrievalEvaluator();

        var result = await evaluator.EvaluateAsync(
            messages: [new ChatMessage(ChatRole.User, Question)], // the question asked to the model
            modelResponse: ragResult.Response, // the model's response to the question
            chatConfiguration: new ChatConfiguration(_fixture.JudgeClient), // judge model
            additionalContext: [new RetrievalEvaluatorContext(searchResult)]); // retrieved chunks

        var retrievalScore = result.Get<NumericMetric>(RetrievalEvaluator.RetrievalMetricName);
        Assert.True(retrievalScore.Value >= ConfidenceThreshold);
    }

    [Fact]
    public async Task RagResponse_IsGroundedInRetrievedContext()
    {
        // store prior to evaluation
        await _ragService.StoreAsync([
            "Employees receive 20 days of paid vacation each year.",
            "Employees can work remotely two days per week.",
            "The office opens at 9 a.m. on weekdays."
        ]);

        var ragResult = await _ragService.AskAsync(Question);
        var searchResult = string.Join("\n\n", ragResult.RetrievedChunks);

        // evaluates whether the answer is supported by the same context sent to the model.
        var evaluator = new GroundednessEvaluator();

        var groundedness = await evaluator.EvaluateAsync(
            messages: [new ChatMessage(ChatRole.User, Question)],
            modelResponse: ragResult.Response,
            chatConfiguration: new ChatConfiguration(_fixture.JudgeClient),
            additionalContext: [new GroundednessEvaluatorContext(searchResult)]);

        var groundednessScore = groundedness.Get<NumericMetric>(GroundednessEvaluator.GroundednessMetricName);
        Assert.True(groundednessScore.Value >= ConfidenceThreshold);
    }
}