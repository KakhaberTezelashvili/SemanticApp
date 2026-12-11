using Microsoft.AspNetCore.Mvc;

namespace SemanticApp.API.Controllers;

[ApiController]
[Route("[controller]")]
public class SemanticController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok("All Good !!!");
    }
}
