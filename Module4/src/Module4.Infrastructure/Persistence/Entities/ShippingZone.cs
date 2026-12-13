using System;
using System.Collections.Generic;

namespace Module4.Infrastructure.Persistence.Entities;

public partial class ShippingZone
{
    public int Id { get; set; }

    public string Province { get; set; } = null!;

    public decimal BaseFee { get; set; }

    public decimal OverweightSurcharge { get; set; }

    public decimal WeightThresholdKg { get; set; }

    public int EstimatedDays { get; set; }

    public bool IsActive { get; set; }
}
