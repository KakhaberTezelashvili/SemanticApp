using Microsoft.Extensions.AI;
using OpenAI;

var builder = WebApplication.CreateBuilder(args);

var apiKey = builder.Configuration["OpenAI:ApiKey"];
var modelName = builder.Configuration["OpenAI:ModelName"];

builder.Services.AddDistributedMemoryCache();

// Adds Singleton IChatClient to the DI container
// UseDistributedCache() - pulls cache provider from DI container
// UseFunctionInvocation() - enables function calling support, pulls logger from DI container
//UseLogging - enables logging support, pulls logger from DI container
builder.Services.AddChatClient(new OpenAIClient(apiKey).GetChatClient(modelName).AsIChatClient())
    .UseLogging()
    .UseFunctionInvocation()
    .UseDistributedCache();

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

app.MapOpenApi();
app.UseSwaggerUI(options => options.SwaggerEndpoint("../openapi/v1.json", "SemanticApp API v1"));
app.MapControllers();

app.Run();