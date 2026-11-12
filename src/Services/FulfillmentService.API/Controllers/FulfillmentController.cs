using Microsoft.AspNetCore.Mvc;

namespace FulfillmentService.API.Controllers;

[ApiController]
[Route("api/fulfillment")]
public class FulfillmentController : ControllerBase
{
    [HttpGet("health")]
    public IActionResult Health() => Ok(new
    {
        Service = "FulfillmentService.API",
        Status = "Healthy (Minggu 1 DB Ready - Implementasi Mock Provider & Polly di Minggu 3)",
        TimestampUtc = DateTime.UtcNow
    });
}

