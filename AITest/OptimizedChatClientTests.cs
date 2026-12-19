using Microsoft.Extensions.AI;
using Microsoft.Extensions.AI.Evaluation;
using Microsoft.Extensions.AI.Evaluation.Quality;
using Microsoft.Extensions.AI.Evaluation.Reporting;
using Microsoft.Extensions.AI.Evaluation.Reporting.Storage;
using Microsoft.Extensions.DependencyInjection;

namespace AITest;

// this version of evaluation uses a judge AI to grade chatclient response
// and caches the results for future runs.
public class OptimizedChatClientTests : IClassFixture<SemanticAppFixture>
{
    private const double ConfidenceThreshold = 4;

    private readonly IChatClient _chatClient;
    private readonly IChatClient _judgeClient;

    public OptimizedChatClientTests(SemanticAppFixture fixture)
    {
        _chatClient = fixture.Services.GetRequiredService<IChatClient>();
        _judgeClient = fixture.Services.GetRequiredKeyedService<IChatClient>("judgeClient");
    }

    [Fact]
    public async Task ChatClient_AnswersQuestionRelevantly()
    {
        var messages = new List<ChatMessage>
        {
            new(ChatRole.User, "What is the capital of France?")
        };

        var response = await _chatClient.GetResponseAsync(messages);

        // Configure relevance evaluation with cached judge responses.
        var cacheConfig = CreateReportingConfiguration(new RelevanceEvaluator());

        // Scenario - identity of cached record
        // Technically, each scenario is stored in dedicated folder
        await using var scenario = await cacheConfig
            .CreateScenarioRunAsync(nameof(ChatClient_AnswersQuestionRelevantly));

        // Grade the AI's answer, and save the result inside that folder.
        var result = await scenario.EvaluateAsync(messages, response);

        // contains value - score from 1 to 5
        // reason - reasoning text
        // name - what we test
        var metric = result.Get<NumericMetric>(RelevanceEvaluator.RelevanceMetricName);

        Assert.True(metric.Value >= ConfidenceThreshold);
    }

    [Fact]
    public async Task ChatClient_ProducesCoherentResponse()
    {
        var messages = new List<ChatMessage>
        {
            new(ChatRole.User, "Explain in two sentences what photosynthesis is.")
        };

        var response = await _chatClient.GetResponseAsync(messages);

        // Get cache configuration
        var configuration = CreateReportingConfiguration(new CoherenceEvaluator());

        // Dedicated folder is created per scenario,
        // which serves caching and reporting.
        await using var scenario = await configuration.CreateScenarioRunAsync(nameof(ChatClient_ProducesCoherentResponse));

        // Run evaluation and save the result inside scenario folder.
        var result = await scenario.EvaluateAsync(messages, response);

        // value - score from 1 to 5
        // reason - reasoning text
        // name - what we test
        var metric = result.Get<NumericMetric>(CoherenceEvaluator.CoherenceMetricName);

        Assert.True(metric.Value >= ConfidenceThreshold);
    }

    // This method sets up the cache for the judge AI.
    private ReportingConfiguration CreateReportingConfiguration(IEvaluator evaluator)
    {
        var cachePath = Path.Combine(Path.GetTempPath(), "SemanticApp", "evaluation-cache");
        var judgeConfig = new ChatConfiguration(_judgeClient);

        return DiskBasedReportingConfiguration.Create(
            storageRootPath: cachePath,     // where to store the cache
            evaluators: [evaluator],        // what we want to evaluate
            chatConfiguration: judgeConfig, // whos is judge
            enableResponseCaching: true);   // turn on caching
    }
}