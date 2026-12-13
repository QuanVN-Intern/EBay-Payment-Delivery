using System;
using System.Collections.Generic;

namespace Module4.Infrastructure.Persistence.Entities;

public partial class CheckoutSession
{
    public int Id { get; set; }

    public int BuyerId { get; set; }

    public int AddressId { get; set; }

    public string PaymentMethod { get; set; } = null!;

    public int? ShippingCouponId { get; set; }

    public decimal ShippingDiscount { get; set; }

    public decimal DepositAmount { get; set; }

    public decimal TotalPrice { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Address Address { get; set; } = null!;

    public virtual User Buyer { get; set; } = null!;

    public virtual ICollection<CouponUsage> CouponUsages { get; set; } = new List<CouponUsage>();

    public virtual ICollection<OrderTable> OrderTables { get; set; } = new List<OrderTable>();

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

    public virtual Coupon? ShippingCoupon { get; set; }

    public virtual ICollection<TransactionLog> TransactionLogs { get; set; } = new List<TransactionLog>();
}
