using Microsoft.AspNetCore.Mvc;

namespace Aboba.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Check()
    {
        return Ok(new { status = "OK", time = DateTime.Now });
    }
}