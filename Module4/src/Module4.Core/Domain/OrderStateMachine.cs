using Module4.Core.Errors;

namespace Module4.Core.Domain;

public static class OrderStateMachine
{
    private static readonly IReadOnlyDictionary<(OrderStatus From, OrderStatus To), HashSet<TransitionSource>> Transitions =
        new Dictionary<(OrderStatus From, OrderStatus To), HashSet<TransitionSource>>
        {
            [(OrderStatus.PendingPayment, OrderStatus.Paid)] = [TransitionSource.Payment, TransitionSource.Admin],
            [(OrderStatus.PendingPayment, OrderStatus.Cancelled)] = [TransitionSource.Buyer, TransitionSource.Admin, TransitionSource.CancelJob],
            [(OrderStatus.Paid, OrderStatus.Confirmed)] = [TransitionSource.Seller, TransitionSource.Admin],
            [(OrderStatus.Paid, OrderStatus.Cancelled)] = [TransitionSource.Buyer, TransitionSource.Seller, TransitionSource.Admin],
            [(OrderStatus.Confirmed, OrderStatus.Shipping)] = [TransitionSource.Seller, TransitionSource.ShippingApi, TransitionSource.Admin],
            [(OrderStatus.Confirmed, OrderStatus.Cancelled)] = [TransitionSource.Seller, TransitionSource.Admin],
            [(OrderStatus.Shipping, OrderStatus.Delivered)] = [TransitionSource.ShippingApi, TransitionSource.Seller, TransitionSource.Admin],
            [(OrderStatus.Shipping, OrderStatus.DeliveryFailed)] = [TransitionSource.ShippingApi, TransitionSource.Seller, TransitionSource.Admin],
            [(OrderStatus.DeliveryFailed, OrderStatus.Shipping)] = [TransitionSource.ShippingApi, TransitionSource.Seller, TransitionSource.Admin],
            [(OrderStatus.DeliveryFailed, OrderStatus.Cancelled)] = [TransitionSource.Seller, TransitionSource.Admin],
            [(OrderStatus.Delivered, OrderStatus.ReturnRequested)] = [TransitionSource.Buyer, TransitionSource.Admin],
            [(OrderStatus.ReturnRequested, OrderStatus.Refunded)] = [TransitionSource.Seller, TransitionSource.Admin, TransitionSource.Payment],
        };

    public static bool IsValidTransition(OrderStatus from, OrderStatus to) =>
        Transitions.ContainsKey((from, to));

    public static bool IsAllowed(TransitionSource source, OrderStatus from, OrderStatus to) =>
        Transitions.TryGetValue((from, to), out var sources) && sources.Contains(source);

    public static void EnsureAllowed(OrderStatus from, OrderStatus to, TransitionSource source)
    {
        if (!Transitions.TryGetValue((from, to), out var sources))
        {
            throw new DomainException(
                ErrorCode.InvalidTransition,
                $"Transition from {from} to {to} is not allowed.");
        }

        if (!sources.Contains(source))
        {
            throw new DomainException(
                ErrorCode.ForbiddenTransition,
                $"Source {source} cannot transition order from {from} to {to}.");
        }
    }

    public static IReadOnlyList<OrderStatus> NextStatuses(OrderStatus from) =>
        Transitions.Keys.Where(k => k.From == from).Select(k => k.To).ToArray();
}
