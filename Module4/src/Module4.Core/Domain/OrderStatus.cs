namespace Module4.Core.Domain;

public enum OrderStatus
{
    PendingPayment,
    Paid,
    Confirmed,
    Shipping,
    Delivered,
    DeliveryFailed,
    Cancelled,
    ReturnRequested,
    Refunded
}
