using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using OpenAI;

namespace AITest;

// Fixture is used to provide customized application builder to test classes.
// Simply by overriding ConfigureWebHost method, we can customize all parts of application builder:
// DI container, configuration, logging, etc.

// NOTE: we can have multiple fixtures for different test classes

public class SemanticAppFixture : WebApplicationFactory<Program>
{
    public IChatClient JudgeClient => Services.GetRequiredKeyedService<IChatClient>("judgeClient");

    override protected void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            services.AddKeyedSingleton("judgeClient", (_, _) =>
            {
                var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
                var judgeModel = "gpt-4o";

                return new OpenAIClient(apiKey).GetChatClient(judgeModel).AsIChatClient();
            });
        });
    }
}