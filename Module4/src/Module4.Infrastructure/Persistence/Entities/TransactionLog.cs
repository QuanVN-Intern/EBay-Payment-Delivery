using System;
using System.Collections.Generic;

namespace Module4.Infrastructure.Persistence.Entities;

public partial class TransactionLog
{
    public int Id { get; set; }

    public string? TransactionId { get; set; }

    public Guid? CorrelationId { get; set; }

    public string SourceModule { get; set; } = null!;

    public string? TargetModule { get; set; }

    public string Operation { get; set; } = null!;

    public int? OrderId { get; set; }

    public int? CheckoutSessionId { get; set; }

    public bool IsSuccess { get; set; }

    public int? HttpStatus { get; set; }

    public int? DurationMs { get; set; }

    public string? ErrorMessage { get; set; }

    public byte[]? SensitivePayload { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual CheckoutSession? CheckoutSession { get; set; }

    public virtual OrderTable? Order { get; set; }
}
