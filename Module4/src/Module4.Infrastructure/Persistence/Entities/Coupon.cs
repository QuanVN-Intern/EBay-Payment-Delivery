using System;
using System.Collections.Generic;

namespace Module4.Infrastructure.Persistence.Entities;

public partial class Coupon
{
    public int Id { get; set; }

    public string? Code { get; set; }

    public decimal? DiscountPercent { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public int? MaxUsage { get; set; }

    public int? ProductId { get; set; }

    public string Type { get; set; } = null!;

    public int? SellerId { get; set; }

    public bool IsActive { get; set; }

    public virtual ICollection<CheckoutSession> CheckoutSessions { get; set; } = new List<CheckoutSession>();

    public virtual ICollection<CouponUsage> CouponUsages { get; set; } = new List<CouponUsage>();

    public virtual ICollection<OrderTable> OrderTables { get; set; } = new List<OrderTable>();

    public virtual Product? Product { get; set; }

    public virtual User? Seller { get; set; }
}
