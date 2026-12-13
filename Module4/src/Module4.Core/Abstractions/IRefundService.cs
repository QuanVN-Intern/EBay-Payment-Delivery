namespace Module4.Core.Abstractions;

// Implemented by Dev 2 RefundService (or fake until ready); called by ICancelOrderService.
public interface IRefundService
{
    Task RefundOrderAsync(int orderId, string reason, CancellationToken ct);
}
