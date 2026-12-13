namespace Module4.Core.Contracts;

// Built by IShippingFeeCalculator (Dev 3); consumed by ICheckoutService.
public record ShippingFeeQuote(decimal Fee, int EstimatedDays);

// Built by Shipping/Order callers; consumed by IShippingProvider (Dev 3).
public record CreateShipmentRequest(
    int OrderId,
    int SellerId,
    string RecipientName,
    string RecipientPhone,
    string AddressLine,
    string Province,
    decimal WeightKg,
    Guid CorrelationId);

// Built by IShippingProvider (Dev 3); consumed by Shipping/Order callers.
public record CreateShipmentResult(
    bool Success,
    string? TrackingNumber,
    string? Carrier,
    string? Error);

// Built by IShippingProvider (Dev 3); consumed by Shipping/Order callers.
public record TrackingResult(
    string TrackingNumber,
    string Status,
    DateTime? EstimatedArrival,
    string? Error);
