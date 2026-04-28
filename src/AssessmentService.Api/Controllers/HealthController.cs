using Microsoft.AspNetCore.Mvc;

namespace AssessmentService.Api.Controllers;

[ApiController]
[Route("health")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Health() => Ok(new { status = "Healthy", timestamp = DateTime.UtcNow });

    [HttpGet("ready")]
    public IActionResult Ready() => Ok(new { status = "Ready", timestamp = DateTime.UtcNow });
}
