using Microsoft.Extensions.AI;
using Microsoft.Extensions.AI.Evaluation;
using Microsoft.Extensions.AI.Evaluation.Quality;
using Microsoft.Extensions.DependencyInjection;

namespace AITest;

public class ChatClientTests : IClassFixture<SemanticAppFixture>
{
    // Quality evaluators score responses on a 1-5 scale.
    private const double MinimumScore = 4;

    private readonly IChatClient _chatClient;

    public ChatClientTests(SemanticAppFixture fixture)
    {
        _chatClient = fixture.Services.GetRequiredService<IChatClient>();
    }

    [Fact]
    public async Task ChatClient_AnswersQuestionRelevantly()
    {
        var messages = new List<ChatMessage> { new(ChatRole.User, "What is the capital of France?") };
        ChatResponse response = await _chatClient.GetResponseAsync(messages);

        EvaluationResult result = await new RelevanceEvaluator().EvaluateAsync(
            messages, response, new ChatConfiguration(_chatClient));

        NumericMetric relevance = result.Get<NumericMetric>(RelevanceEvaluator.RelevanceMetricName);
        Assert.True(relevance.Value >= MinimumScore,
            $"Relevance score {relevance.Value} is below {MinimumScore}. Response: {response.Text}");
    }

    [Fact]
    public async Task ChatClient_ProducesCoherentResponse()
    {
        var messages = new List<ChatMessage>
        {
            new(ChatRole.User, "Explain in two sentences what photosynthesis is.")
        };
        ChatResponse response = await _chatClient.GetResponseAsync(messages);

        EvaluationResult result = await new CoherenceEvaluator().EvaluateAsync(
            messages, response, new ChatConfiguration(_chatClient));

        NumericMetric coherence = result.Get<NumericMetric>(CoherenceEvaluator.CoherenceMetricName);
        Assert.True(coherence.Value >= MinimumScore,
            $"Coherence score {coherence.Value} is below {MinimumScore}. Response: {response.Text}");
    }
}
