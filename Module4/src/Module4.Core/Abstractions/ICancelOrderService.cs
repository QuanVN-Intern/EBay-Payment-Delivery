using Module4.Core.Domain;

namespace Module4.Core.Abstractions;

// Implemented by Infrastructure CancelOrderService; called by OrdersController and cancel jobs.
public interface ICancelOrderService
{
    Task CancelAsync(int orderId, TransitionSource source, int? changedBy, string reason, CancellationToken ct);
}
