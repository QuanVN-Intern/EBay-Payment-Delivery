namespace Module4.Core.Contracts;

// Built by Web/Api callers; consumed by ICheckoutService.
public record CheckoutItemRequest(int ProductId, int Quantity);

// Built by Web/Api callers; consumed by ICheckoutService.
public record SellerVoucherSelection(int SellerId, string Code);

// Built by Web/Api callers; consumed by CheckoutController and ICheckoutService.
public record CheckoutRequest(
    int AddressId,
    string PaymentMethod,
    List<CheckoutItemRequest> Items,
    List<SellerVoucherSelection>? SellerVouchers,
    string? ShippingCouponCode,
    int? AuctionOrderId);

// Built by ICheckoutService/IOrderQueryService; consumed by Web/Api callers.
public record OrderLineDto(
    int ProductId,
    string Title,
    int Quantity,
    decimal UnitPrice,
    decimal LineTotal);

// Built by ICheckoutService; consumed by Web/Api callers.
public record OrderPreviewDto(
    int SellerId,
    string SellerName,
    List<OrderLineDto> Lines,
    decimal Subtotal,
    string? VoucherCode,
    decimal DiscountAmount,
    decimal TotalWeightKg,
    decimal ShippingFee,
    decimal ShippingDiscount,
    decimal DepositAmount,
    decimal Total,
    int EstimatedDays);

// Built by ICheckoutService; consumed by CheckoutController and Web callers.
public record CheckoutPreviewResponse(
    List<OrderPreviewDto> Orders,
    decimal ShippingDiscountTotal,
    decimal DepositTotal,
    decimal GrandTotal,
    decimal PayableNow);

// Built by ICheckoutService/IOrderQueryService; consumed by Web/Api callers.
public record OrderSummaryDto(
    int OrderId,
    int SellerId,
    string Status,
    decimal Total,
    decimal DepositAmount);

// Built by ICheckoutService; consumed by CheckoutController and Web callers.
public record CheckoutResponse(
    int SessionId,
    string PaymentMethod,
    decimal GrandTotal,
    decimal DepositTotal,
    decimal PayableNow,
    DateTime PaymentDeadline,
    List<OrderSummaryDto> Orders);

// Built by IOrderQueryService; consumed by CheckoutController and Web callers.
public record CheckoutSessionDto(
    int SessionId,
    string PaymentMethod,
    decimal GrandTotal,
    decimal DepositTotal,
    decimal ShippingDiscountTotal,
    DateTime CreatedAt,
    List<OrderSummaryDto> Orders);
