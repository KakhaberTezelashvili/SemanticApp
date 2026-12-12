using Microsoft.Extensions.AI;
using OpenAI;
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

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