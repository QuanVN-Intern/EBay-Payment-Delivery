using Module4.Core.Contracts;

namespace Module4.Core.Abstractions;

// Implemented by Dev 3 ShippingFeeCalculator (or fake until ready); called by ICheckoutService.
public interface IShippingFeeCalculator
{
    Task<ShippingFeeQuote> CalculateAsync(string? province, decimal totalWeightKg, CancellationToken ct);
}
