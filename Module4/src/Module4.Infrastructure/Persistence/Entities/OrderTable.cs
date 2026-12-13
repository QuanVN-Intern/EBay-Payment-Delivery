using System;
using System.Collections.Generic;

namespace Module4.Infrastructure.Persistence.Entities;

public partial class OrderTable
{
    public int Id { get; set; }

    public int? BuyerId { get; set; }

    public int? AddressId { get; set; }

    public DateTime? OrderDate { get; set; }

    public decimal? TotalPrice { get; set; }

    public string? Status { get; set; }

    public int? CheckoutSessionId { get; set; }

    public int? SellerId { get; set; }

    public string SourceType { get; set; } = null!;

    public string? PaymentMethod { get; set; }

    public decimal Subtotal { get; set; }

    public int? VoucherId { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal TotalWeightKg { get; set; }

    public decimal ShippingFee { get; set; }

    public decimal ShippingDiscount { get; set; }

    public decimal DepositAmount { get; set; }

    public DateTime? PaymentDeadline { get; set; }

    public string? CancelReason { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual Address? Address { get; set; }

    public virtual User? Buyer { get; set; }

    public virtual CheckoutSession? CheckoutSession { get; set; }

    public virtual ICollection<CouponUsage> CouponUsages { get; set; } = new List<CouponUsage>();

    public virtual ICollection<Dispute> Disputes { get; set; } = new List<Dispute>();

    public virtual ICollection<EmailLog> EmailLogs { get; set; } = new List<EmailLog>();

    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual ICollection<OrderStatusHistory> OrderStatusHistories { get; set; } = new List<OrderStatusHistory>();

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

    public virtual ICollection<ReturnRequest> ReturnRequests { get; set; } = new List<ReturnRequest>();

    public virtual User? Seller { get; set; }

    public virtual ShippingInfo? ShippingInfo { get; set; }

    public virtual ICollection<TransactionLog> TransactionLogs { get; set; } = new List<TransactionLog>();

    public virtual Coupon? Voucher { get; set; }
}
