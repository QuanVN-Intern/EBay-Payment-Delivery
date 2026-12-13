using Module4.Core.Contracts;

namespace Module4.Core.Abstractions;

// Implemented by Dev 2 payment providers; called by Payment/Checkout and IRefundService.
public interface IPaymentProvider
{
    string Name { get; }
    Task<PaymentInitResult> CreateAsync(PaymentCreateRequest r, CancellationToken ct);
    Task<PaymentConfirmResult> ConfirmAsync(PaymentConfirmRequest r, CancellationToken ct);
    Task<PaymentRefundResult> RefundAsync(PaymentRefundRequest r, CancellationToken ct);
}
