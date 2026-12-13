using Module4.Core.Contracts;
using Module4.Core.Domain;

namespace Module4.Core.Abstractions;

// Implemented by Infrastructure OrderQueryService; called by CheckoutController and OrdersController.
public interface IOrderQueryService
{
    Task<CheckoutSessionDto> GetSessionAsync(int sessionId, ICurrentUser user, CancellationToken ct);
    Task<PagedResult<OrderListItemDto>> ListAsync(ICurrentUser user, string? status, int page, int pageSize, CancellationToken ct);
    Task<OrderDetailDto> GetAsync(int orderId, ICurrentUser user, CancellationToken ct);
    // ResolveSource: Admin->Admin; is the order's seller->Seller; is the buyer->Buyer; otherwise NotFound
    Task<TransitionSource> ResolveSourceAsync(int orderId, ICurrentUser user, CancellationToken ct);
}
