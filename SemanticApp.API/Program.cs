using Microsoft.Extensions.AI;
using OpenAI;
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
        var modelName = builder.Configuration["ModelName"];

        const string telemetrySourceName = "SemanticApp";

        builder.Services.AddOpenTelemetry()
            .ConfigureResource(resource => resource.AddService(telemetrySourceName))
            .WithTracing(tracing => tracing
                .AddAspNetCoreInstrumentation()
                .AddSource(telemetrySourceName))
            .WithMetrics(metrics => metrics
                .AddMeter(telemetrySourceName))
            .WithLogging()
            .UseOtlpExporter();

        var provider = new OpenAIClient(apiKey);
        var chatClient = provider.GetChatClient(modelName).AsIChatClient();

        builder.Services.AddChatClient(chatClient);

        builder.Services.AddControllers();
        builder.Services.AddOpenApi();

        var app = builder.Build();

        app.MapOpenApi();
        app.UseSwaggerUI(options => options.SwaggerEndpoint("../openapi/v1.json", "SemanticApp API v1"));
        app.MapControllers();

        app.Run();
    }
}