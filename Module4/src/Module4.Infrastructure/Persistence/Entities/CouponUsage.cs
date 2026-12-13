using System;
using System.Collections.Generic;

namespace Module4.Infrastructure.Persistence.Entities;

public partial class CouponUsage
{
    public int Id { get; set; }

    public int CouponId { get; set; }

    public int UserId { get; set; }

    public int? OrderId { get; set; }

    public int? CheckoutSessionId { get; set; }

    public DateTime UsedAt { get; set; }

    public bool IsReleased { get; set; }

    public virtual CheckoutSession? CheckoutSession { get; set; }

    public virtual Coupon Coupon { get; set; } = null!;

    public virtual OrderTable? Order { get; set; }

    public virtual User User { get; set; } = null!;
}
