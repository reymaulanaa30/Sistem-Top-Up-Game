using Microsoft.AspNetCore.Mvc;

namespace PaymentService.API.Controllers;

[ApiController]
[Route("api/payments")]
public class PaymentsController : ControllerBase
{
    [HttpGet("health")]
    public IActionResult Health() => Ok(new
    {
        Service = "PaymentService.API",
        Status = "Healthy (Minggu 1 DB Ready - Implementasi Webhook di Minggu 3)",
        TimestampUtc = DateTime.UtcNow
    });
}

