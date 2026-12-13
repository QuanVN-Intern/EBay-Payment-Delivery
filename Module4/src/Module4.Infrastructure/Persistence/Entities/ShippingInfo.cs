using System;
using System.Collections.Generic;

namespace Module4.Infrastructure.Persistence.Entities;

public partial class ShippingInfo
{
    public int Id { get; set; }

    public int? OrderId { get; set; }

    public string? Carrier { get; set; }

    public string? TrackingNumber { get; set; }

    public string? Status { get; set; }

    public DateTime? EstimatedArrival { get; set; }

    public int? SellerId { get; set; }

    public int RetryCount { get; set; }

    public string? FailureReason { get; set; }

    public DateTime? DeliveredAt { get; set; }

    public DateTime LastUpdated { get; set; }

    public virtual OrderTable? Order { get; set; }

    public virtual User? Seller { get; set; }
}
