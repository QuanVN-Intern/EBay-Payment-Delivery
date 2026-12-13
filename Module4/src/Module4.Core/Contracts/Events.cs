using Module4.Core.Domain;

namespace Module4.Core.Contracts;

// Built by IOrderStatusService; published by IOrderEventPublisher and consumed by IOrderEventHandler (Dev 4).
public record OrderStatusChangedEvent(
    int OrderId,
    OrderStatus FromStatus,
    OrderStatus ToStatus,
    TransitionSource Source,
    int? ChangedBy,
    string? Note,
    DateTime OccurredAtUtc);
