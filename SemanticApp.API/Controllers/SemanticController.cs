using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.AI;
using SemanticApp.API.Tools;

namespace SemanticApp.API.Controllers;

[ApiController]
[Route("[controller]")]
public class SemanticController : ControllerBase
{
    private readonly ILogger<SemanticController> _logger;
    private readonly IChatClient _chatClient;

    public SemanticController(ILogger<SemanticController> logger, IChatClient chatClient)
    {
        _logger = logger;
        _chatClient = chatClient;
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] string prompt)
    {
        var response = await _chatClient.GetResponseAsync(prompt);

        return Ok($"Response: {response.Text}, Input Tokens: {response.Usage!.InputTokenCount}, Output Tokens: {response.Usage.OutputTokenCount}");
    }
}
