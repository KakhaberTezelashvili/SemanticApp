using Microsoft.Extensions.AI;
using Microsoft.Extensions.AI.Evaluation;
using Microsoft.Extensions.AI.Evaluation.Quality;
using Microsoft.Extensions.DependencyInjection;

namespace AITest;

// For simple test configuration, we can use ConfigurationBuilder,
// but this case we wanted to target configured chatclient from main app.
public class ChatClientTests : IClassFixture<SemanticAppFixture>
{
    private const double ConfidenceThreshold = 4;

    private readonly IChatClient _chatClient;
    private readonly IChatClient _judgeClient;

    public ChatClientTests(SemanticAppFixture fixture)
    {
        // chatclient to test
        _chatClient = fixture.Services.GetRequiredService<IChatClient>();

        // chatclient to evaluate the response from the model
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

        // what we want to evaluate
        var evaluator = new RelevanceEvaluator();

        var result = await evaluator.EvaluateAsync(
            messages: messages,      // what I asked
            modelResponse: response, // what model answered
            chatConfiguration: new ChatConfiguration(_judgeClient)); // judge model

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

        var evaluator = new CoherenceEvaluator();

        var result = await evaluator.EvaluateAsync(
            messages: messages,      // what we asked
            modelResponse: response, // what model answered
            chatConfiguration: new ChatConfiguration(_judgeClient)); // judge model

        // value - score from 1 to 5
        // reason - reasoning text
        // name - what we test
        var metric = result.Get<NumericMetric>(CoherenceEvaluator.CoherenceMetricName);

        Assert.True(metric.Value >= ConfidenceThreshold);
    }
}
