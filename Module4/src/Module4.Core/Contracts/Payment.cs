namespace Module4.Core.Contracts;

// Built by Checkout/Payment callers; consumed by IPaymentProvider (Dev 2).
public record PaymentCreateRequest(
    int CheckoutSessionId,
    decimal Amount,
    string Currency,
    string PaymentType,
    Guid CorrelationId); // PaymentType: "Full" | "Deposit"

// Built by IPaymentProvider (Dev 2); consumed by Payment/Checkout callers.
public record PaymentInitResult(
    bool Success,
    string? TransactionId,
    string? ApprovalUrl,
    string? Error);

// Built by Payment callers; consumed by IPaymentProvider (Dev 2).
public record PaymentConfirmRequest(string TransactionId, Guid CorrelationId);

// Built by IPaymentProvider (Dev 2); consumed by Payment callers.
public record PaymentConfirmResult(
    bool Success,
    string? TransactionId,
    decimal Amount,
    string? Error);

// Built by IRefundService (Dev 2); consumed by IPaymentProvider (Dev 2).
public record PaymentRefundRequest(
    int OrderId,
    string OriginalTransactionId,
    decimal Amount,
    string Reason,
    Guid CorrelationId);

// Built by IPaymentProvider (Dev 2); consumed by IRefundService (Dev 2).
public record PaymentRefundResult(
    bool Success,
    string? RefundTransactionId,
    string? Error);
