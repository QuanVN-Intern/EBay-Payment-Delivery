using Module4.Core.Domain;

namespace Module4.Core.Contracts;

// Built by IOrderQueryService; consumed by OrdersController and Web callers.
public record AddressDto(
    string? FullName,
    string? Phone,
    string? Street,
    string? City,
    string? State,
    string? Country);

// Built by IOrderQueryService; consumed by OrdersController and Web callers.
public record StatusHistoryDto(
    string? FromStatus,
    string ToStatus,
    string Source,
    string? Note,
    DateTime ChangedAt);

// Built by IOrderQueryService; consumed by OrdersController and Web callers.
public record OrderListItemDto(
    int OrderId,
    int? SessionId,
    int? SellerId,
    string? SellerName,
    string Status,
    decimal Total,
    string? PaymentMethod,
    DateTime? OrderDate,
    DateTime? PaymentDeadline,
    int ItemCount);

// Built by IOrderQueryService; consumed by OrdersController and Web callers.
public record PagedResult<T>(
    List<T> Items,
    int Page,
    int PageSize,
    int TotalCount);

// Built by IOrderQueryService; consumed by OrdersController and Web callers.
public record OrderDetailDto(
    int OrderId,
    int? SessionId,
    int BuyerId,
    int? SellerId,
    string? SellerName,
    string Status,
    string SourceType,
    string? PaymentMethod,
    List<OrderLineDto> Lines,
    decimal Subtotal,
    string? VoucherCode,
    decimal DiscountAmount,
    decimal ShippingFee,
    decimal ShippingDiscount,
    decimal DepositAmount,
    decimal Total,
    DateTime? PaymentDeadline,
    DateTime? OrderDate,
    string? CancelReason,
    AddressDto? ShippingAddress,
    string? Carrier,
    string? TrackingNumber,
    string? ShippingStatus,
    List<StatusHistoryDto> History);

// Built by Web/Api callers; consumed by OrdersController and ICancelOrderService.
public record CancelOrderRequest(string? Reason);

// Built by Web/Api callers; consumed by OrdersController and IOrderStatusService.
public record UpdateOrderStatusRequest(string ToStatus, string? Note);

// Built by Api/jobs/services; consumed by IOrderStatusService.
public record TransitionRequest(
    int OrderId,
    OrderStatus ToStatus,
    TransitionSource Source,
    int? ChangedBy,
    string? Note);
