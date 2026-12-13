namespace Module4.Core.Pricing;

public record CouponInfo(
    int Id,
    string Code,
    CouponType Type,
    int? SellerId,
    int? ProductId,
    decimal DiscountPercent,
    DateTime? StartDate,
    DateTime? EndDate,
    int? MaxUsage,
    bool IsActive,
    int UsedCount);
