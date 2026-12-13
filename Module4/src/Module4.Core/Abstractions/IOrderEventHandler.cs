using Module4.Core.Contracts;

namespace Module4.Core.Abstractions;

// Implemented by Dev 4 notification/background handlers; called by IOrderEventPublisher.
public interface IOrderEventHandler
{
    Task HandleAsync(OrderStatusChangedEvent e, CancellationToken ct);
}
