using System.ComponentModel.DataAnnotations;
using TopupDist.Contracts.Enums;

namespace TopupDist.Contracts.DTOs;

public record CreateOrderRequest(
    [Required] Guid ProductId,
    [Required, MaxLength(100)] string TargetGameUserId,
    [MaxLength(50)] string? TargetZoneId,
    [Required] PaymentMethod PaymentMethod,
    Guid? UserId = null
);

public record OrderResponse(
    Guid Id,
    string OrderNumber,
    Guid? UserId,
    Guid ProductId,
    string ProductName,
    string GameName,
    string GameCategory,
    decimal Amount,
    string TargetGameUserId,
    string? TargetZoneId,
    string PaymentMethod,
    string Status,
    string? VoucherCode,
    string? Notes,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc
);

public record UpdateOrderStatusRequest(
    OrderStatus Status,
    string? VoucherCode = null,
    string? Notes = null
);

