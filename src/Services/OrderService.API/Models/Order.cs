using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TopupDist.Contracts.Enums;

namespace OrderService.API.Models;

public class Order
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required, MaxLength(40)]
    public string OrderNumber { get; set; } = string.Empty;

    public Guid? UserId { get; set; }

    public Guid ProductId { get; set; }

    [Required, MaxLength(150)]
    public string ProductNameSnapshot { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string GameNameSnapshot { get; set; } = string.Empty;

    [Required, MaxLength(30)]
    public string GameCategorySnapshot { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    [Required, MaxLength(100)]
    public string TargetGameUserId { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? TargetZoneId { get; set; }

    public PaymentMethod PaymentMethod { get; set; }

    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    [MaxLength(150)]
    public string? VoucherCode { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }

    [Required, MaxLength(100)]
    public string IdempotencyKey { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAtUtc { get; set; }
}

public class IdempotencyRecord
{
    [Key, MaxLength(100)]
    public string Key { get; set; } = string.Empty;

    public int StatusCode { get; set; }

    [Required]
    public string ResponsePayloadJson { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

