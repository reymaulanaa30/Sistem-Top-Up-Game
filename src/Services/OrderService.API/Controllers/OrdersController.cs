using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderService.API.Data;
using OrderService.API.Models;
using OrderService.API.Services;
using TopupDist.Common.Headers;
using TopupDist.Contracts.DTOs;
using TopupDist.Contracts.Enums;

namespace OrderService.API.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly OrderDbContext _db;
    private readonly CatalogApiClient _catalogClient;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(
        OrderDbContext db,
        CatalogApiClient catalogClient,
        ILogger<OrdersController> logger)
    {
        _db = db;
        _catalogClient = catalogClient;
        _logger = logger;
    }

    [HttpGet("health")]
    public IActionResult Health() => Ok(new { Service = "OrderService.API", Status = "Healthy", TimestampUtc = DateTime.UtcNow });

    [HttpPost]
    public async Task<ActionResult<OrderResponse>> CreateOrder([FromBody] CreateOrderRequest request, CancellationToken ct)
    {
        if (!Request.Headers.TryGetValue(CustomHeaders.IdempotencyKey, out var keyValues) ||
            string.IsNullOrWhiteSpace(keyValues))
        {
            return BadRequest(new { message = $"Header '{CustomHeaders.IdempotencyKey}' wajib disertakan." });
        }

        var idempotencyKey = keyValues.ToString().Trim();

        // Cek apakah request dengan Idempotency-Key ini sudah pernah diproses
        var existingRecord = await _db.IdempotencyRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Key == idempotencyKey, ct);

        if (existingRecord is not null)
        {
            _logger.LogInformation("Idempotency HIT for key {IdempotencyKey}. Returning cached response.", idempotencyKey);
            var cachedOrder = JsonSerializer.Deserialize<OrderResponse>(existingRecord.ResponsePayloadJson);
            return StatusCode(existingRecord.StatusCode, cachedOrder);
        }

        // Validasi harga & ketersediaan produk secara sinkron ke CatalogService.API
        var product = await _catalogClient.GetProductByIdAsync(request.ProductId, ct);
        if (product is null || !product.IsActive)
        {
            return NotFound(new { message = "Produk tidak ditemukan atau sedang tidak aktif di CatalogService." });
        }

        Guid? effectiveUserId = request.UserId;
        if (effectiveUserId is null && Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var claimUserId))
        {
            effectiveUserId = claimUserId;
        }

        var orderNumber = $"ORD-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";

        var order = new Order
        {
            OrderNumber = orderNumber,
            UserId = effectiveUserId,
            ProductId = product.Id,
            ProductNameSnapshot = product.Name,
            GameNameSnapshot = product.GameName,
            GameCategorySnapshot = product.GameCategory,
            Amount = product.Price,
            TargetGameUserId = request.TargetGameUserId.Trim(),
            TargetZoneId = string.IsNullOrWhiteSpace(request.TargetZoneId) ? null : request.TargetZoneId.Trim(),
            PaymentMethod = request.PaymentMethod,
            Status = OrderStatus.Pending,
            IdempotencyKey = idempotencyKey,
            CreatedAtUtc = DateTime.UtcNow
        };

        var dto = MapToDto(order);
        var record = new IdempotencyRecord
        {
            Key = idempotencyKey,
            StatusCode = StatusCodes.Status201Created,
            ResponsePayloadJson = JsonSerializer.Serialize(dto),
            CreatedAtUtc = DateTime.UtcNow
        };

        _db.Orders.Add(order);
        _db.IdempotencyRecords.Add(record);
        await _db.SaveChangesAsync(ct);

        _logger.LogInformation("Created order {OrderNumber} for product {ProductName} (Amount: {Amount})",
            order.OrderNumber, order.ProductNameSnapshot, order.Amount);

        return CreatedAtAction(nameof(GetOrderByNumber), new { orderNumber = order.OrderNumber }, dto);
    }

    [HttpGet("{orderNumber}")]
    public async Task<ActionResult<OrderResponse>> GetOrderByNumber(string orderNumber, CancellationToken ct)
    {
        var normalized = orderNumber.Trim().ToUpperInvariant();
        var order = await _db.Orders.AsNoTracking().FirstOrDefaultAsync(o => o.OrderNumber == normalized, ct);
        if (order is null)
        {
            return NotFound(new { message = $"Order '{orderNumber}' tidak ditemukan." });
        }

        return Ok(MapToDto(order));
    }

    [HttpGet("history")]
    public async Task<ActionResult<List<OrderResponse>>> GetHistory([FromQuery] Guid? userId, CancellationToken ct)
    {
        var query = _db.Orders.AsNoTracking();
        if (userId.HasValue)
        {
            query = query.Where(o => o.UserId == userId.Value);
        }

        var orders = await query
            .OrderByDescending(o => o.CreatedAtUtc)
            .Take(50)
            .ToListAsync(ct);

        return Ok(orders.Select(MapToDto).ToList());
    }

    [HttpPatch("{orderId:guid}/status")]
    public async Task<ActionResult<OrderResponse>> UpdateStatus(Guid orderId, [FromBody] UpdateOrderStatusRequest request, CancellationToken ct)
    {
        var order = await _db.Orders.FirstOrDefaultAsync(o => o.Id == orderId, ct);
        if (order is null)
        {
            return NotFound(new { message = "Order tidak ditemukan." });
        }

        order.Status = request.Status;
        if (!string.IsNullOrWhiteSpace(request.VoucherCode))
        {
            order.VoucherCode = request.VoucherCode.Trim();
        }
        if (!string.IsNullOrWhiteSpace(request.Notes))
        {
            order.Notes = request.Notes.Trim();
        }
        order.UpdatedAtUtc = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);
        _logger.LogInformation("Order {OrderNumber} status updated to {Status}", order.OrderNumber, order.Status);

        return Ok(MapToDto(order));
    }

    private static OrderResponse MapToDto(Order o) => new(
        o.Id,
        o.OrderNumber,
        o.UserId,
        o.ProductId,
        o.ProductNameSnapshot,
        o.GameNameSnapshot,
        o.GameCategorySnapshot,
        o.Amount,
        o.TargetGameUserId,
        o.TargetZoneId,
        o.PaymentMethod.ToString(),
        o.Status.ToString(),
        o.VoucherCode,
        o.Notes,
        o.CreatedAtUtc,
        o.UpdatedAtUtc);
}

