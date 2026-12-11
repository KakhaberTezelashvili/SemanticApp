using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.AI;

namespace SemanticApp.API.Controllers;

[ApiController]
[Route("[controller]")]
public class SemanticController : ControllerBase
{
    private readonly IChatClient _chatClient;

    public SemanticController(IChatClient chatClient)
    {
        _chatClient = chatClient;
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] string prompt)
    {
        //var options = new ChatOptions
        //{
        //    Tools = [AIFunctionFactory.Create(_semanticService.GetSemanticResponse)]
        //};

        var response = await _chatClient.GetResponseAsync(prompt);

        return Ok($"Response: {response.Text}, Input Tokens: {response.Usage.InputTokenCount}, Output Tokens: {response.Usage.OutputTokenCount}");
    }
}
