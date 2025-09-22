using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("[controller]")]
public class TestController : ControllerBase
{
    [HttpGet("ThrowException")]
    public IActionResult ThrowException()
    {
        throw new InvalidOperationException("Sunil: This is a test exception from the controller.");
    }
}