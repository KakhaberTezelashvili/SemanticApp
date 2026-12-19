using Microsoft.Extensions.AI;
using Microsoft.Extensions.AI.Evaluation;
using Microsoft.Extensions.AI.Evaluation.Quality;
using Microsoft.Extensions.DependencyInjection;

namespace AITest;

public class AgentTests : IClassFixture<SemanticAppFixture>
{
    private readonly SemanticAppFixture _fixture;

    public AgentTests(SemanticAppFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task ToolCall_UsesWeatherToolWithCorrectCity()
    {
        // Simple tool the agent can choose to call.
        var getWeather = AIFunctionFactory.Create(
            (string city) => $"Sunny in {city}",
            name: "GetWeather",
            description: "Gets the current weather for a city.");

        var chatClient = _fixture.Services.GetRequiredService<IChatClient>();
        var messages = new List<ChatMessage> { new(ChatRole.User, "What's the weather in Paris?") };

        var response = await chatClient.GetResponseAsync(
            messages,
            new ChatOptions { Tools = [getWeather] });

        // Evaluates whether the model picked the right tool and passed the right city.
        var evaluator = new ToolCallAccuracyEvaluator();

        var result = await evaluator.EvaluateAsync(
            messages: messages,
            modelResponse: response,
            chatConfiguration: new ChatConfiguration(_fixture.JudgeClient),
            additionalContext: [new ToolCallAccuracyEvaluatorContext([getWeather])]);

        var accuracy = result.Get<BooleanMetric>(ToolCallAccuracyEvaluator.ToolCallAccuracyMetricName);

        Assert.True(accuracy.Value);
    }
}
