using Module4.Core.Contracts;

namespace Module4.Core.Abstractions;

// Implemented by Infrastructure OrderStatusService; called by OrdersController, payment/shipping services, and jobs.
public interface IOrderStatusService
{
    Task<OrderStatusChangedEvent> TransitionAsync(TransitionRequest r, CancellationToken ct);
}
