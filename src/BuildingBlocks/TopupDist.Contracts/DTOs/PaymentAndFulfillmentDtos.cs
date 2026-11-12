using System.ComponentModel.DataAnnotations;
using TopupDist.Contracts.Enums;

namespace TopupDist.Contracts.DTOs;

public record CreatePaymentRequest(
    [Required] Guid OrderId,
    [Required] string OrderNumber,
    [Range(1000, 100000000)] decimal Amount,
    [Required] PaymentMethod PaymentMethod
);

public record PaymentResponse(
    Guid Id,
    Guid OrderId,
    string OrderNumber,
    decimal Amount,
    string PaymentMethod,
    string PaymentCode,
    string Status,
    DateTime CreatedAtUtc,
    DateTime? PaidAtUtc
);

public record WebhookSimulationRequest(
    [Required] Guid OrderId,
    bool IsSuccess = true,
    string? FailureReason = null
);

public record FulfillOrderRequest(
    Guid OrderId,
    string OrderNumber,
    Guid ProductId,
    string ProviderCode,
    string GameCategory,
    string TargetGameUserId,
    string? TargetZoneId
);

public record FulfillmentResultDto(
    Guid OrderId,
    string Status,
    string? ProviderReference,
    string? VoucherCode,
    int RetryCount,
    string? Message
);

