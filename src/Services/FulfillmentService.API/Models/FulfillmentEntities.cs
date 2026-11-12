using System.ComponentModel.DataAnnotations;
using TopupDist.Contracts.Enums;

namespace FulfillmentService.API.Models;

public class VoucherStock
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid ProductId { get; set; }

    [Required, MaxLength(120)]
    public string VoucherCode { get; set; } = string.Empty;

    public bool IsUsed { get; set; }

    public Guid? OrderId { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime? UsedAtUtc { get; set; }
}

public class FulfillmentLog
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid OrderId { get; set; }

    [Required, MaxLength(80)]
    public string ProviderReference { get; set; } = string.Empty;

    public FulfillmentStatus Status { get; set; } = FulfillmentStatus.Queued;

    public int RetryCount { get; set; }

    [MaxLength(1000)]
    public string ResponsePayload { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

