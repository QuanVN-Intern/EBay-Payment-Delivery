using System;
using System.Collections.Generic;

namespace Module4.Infrastructure.Persistence.Entities;

public partial class Payment
{
    public int Id { get; set; }

    public int? OrderId { get; set; }

    public int? UserId { get; set; }

    public decimal? Amount { get; set; }

    public string? Method { get; set; }

    public string? Status { get; set; }

    public DateTime? PaidAt { get; set; }

    public string? TransactionId { get; set; }

    public string? Provider { get; set; }

    public string Type { get; set; } = null!;

    public int? CheckoutSessionId { get; set; }

    public string? FailureReason { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual CheckoutSession? CheckoutSession { get; set; }

    public virtual OrderTable? Order { get; set; }

    public virtual User? User { get; set; }
}
