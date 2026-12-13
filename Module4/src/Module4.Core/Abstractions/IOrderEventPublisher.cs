using Module4.Core.Contracts;

namespace Module4.Core.Abstractions;

// Implemented by Infrastructure OrderEventPublisher; called by IOrderStatusService.
public interface IOrderEventPublisher
{
    Task PublishAsync(OrderStatusChangedEvent e, CancellationToken ct);
}
