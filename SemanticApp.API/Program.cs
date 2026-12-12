using Microsoft.Extensions.AI;
using OpenAI;
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using SemanticApp.API.Tools;

var builder = WebApplication.CreateBuilder(args);

var apiKey = builder.Configuration["OpenAI:ApiKey"];
var modelName = builder.Configuration["OpenAI:ModelName"];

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

builder.Services.AddDistributedMemoryCache();

builder.Services.AddChatClient(new OpenAIClient(apiKey).GetChatClient(modelName).AsIChatClient())
    .ConfigureOptions(options =>
    {
        options.Instructions ??= "You are a helpful assistant."; // System prompt
        options.MaxOutputTokens = 1000; // Limit output tokens
        options.Temperature = 0.7f;     // Affects randomness of the output. Lower = pragmatic, Higher - creative
        options.ModelId = modelName;    // Model name. We can override it per request.
        options.Tools = [TimeTool.CreateGetCurrentTimeTool()]; // Give tools to the model.
        options.ToolMode = ChatToolMode.RequireAny; // Set tool usage to either, required, optional or disabled.
    })
    .UseOpenTelemetry(sourceName: telemetrySourceName, configure: options =>
    {
        options.EnableSensitiveData = true;
    })
    .UseFunctionInvocation();

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

app.MapOpenApi();
app.UseSwaggerUI(options => options.SwaggerEndpoint("../openapi/v1.json", "SemanticApp API v1"));
app.MapControllers();

app.Run();