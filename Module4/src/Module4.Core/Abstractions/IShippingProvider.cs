using Module4.Core.Contracts;

namespace Module4.Core.Abstractions;

// Implemented by Dev 3 shipping provider; called by shipping/order services.
public interface IShippingProvider
{
    Task<CreateShipmentResult> CreateShipmentAsync(CreateShipmentRequest r, CancellationToken ct);
    Task<TrackingResult> GetTrackingAsync(string trackingNumber, CancellationToken ct);
}
