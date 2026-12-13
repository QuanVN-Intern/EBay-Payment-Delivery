using Module4.Core.Contracts;

namespace Module4.Core.Abstractions;

// Implemented by Infrastructure CheckoutService; called by CheckoutController.
public interface ICheckoutService
{
    Task<CheckoutPreviewResponse> PreviewAsync(int buyerId, CheckoutRequest r, CancellationToken ct);
    Task<CheckoutResponse> CheckoutAsync(int buyerId, CheckoutRequest r, CancellationToken ct);
}
