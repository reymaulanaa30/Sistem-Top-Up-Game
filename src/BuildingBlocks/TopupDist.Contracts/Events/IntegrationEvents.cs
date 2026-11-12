namespace TopupDist.Contracts.Events;

public record OrderCreatedEvent(
    Guid OrderId,
    string OrderNumber,
    Guid ProductId,
    decimal Amount,
    string PaymentMethod,
    string CorrelationId,
    DateTime OccurredAtUtc
);

public record PaymentSucceededEvent(
    Guid PaymentId,
    Guid OrderId,
    string OrderNumber,
    decimal Amount,
    string CorrelationId,
    DateTime PaidAtUtc
);

public record FulfillmentCompletedEvent(
    Guid OrderId,
    string OrderNumber,
    bool IsSuccess,
    string? VoucherCode,
    string? ProviderReference,
    string? ErrorMessage,
    string CorrelationId,
    DateTime CompletedAtUtc
);

