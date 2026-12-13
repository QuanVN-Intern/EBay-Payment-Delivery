using Module4.Core.Domain;
using Module4.Core.Errors;

namespace Module4.Tests.Core;

public class OrderStateMachineTests
{
    private static readonly Dictionary<(OrderStatus From, OrderStatus To), TransitionSource[]> ExpectedTable = new()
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

    [Fact]
    public void IsValidTransition_AllPairs_MatchesExpectedTable()
    {
        var allStatuses = Enum.GetValues<OrderStatus>();
        Assert.Equal(9, allStatuses.Length);

        foreach (var from in allStatuses)
        {
            foreach (var to in allStatuses)
            {
                var expected = ExpectedTable.ContainsKey((from, to));
                Assert.Equal(expected, OrderStateMachine.IsValidTransition(from, to));
            }
        }
    }

    [Fact]
    public void IsAllowed_AllTableRowsAndSources_MatchesExpectedTable()
    {
        var allSources = Enum.GetValues<TransitionSource>();
        Assert.Equal(7, allSources.Length);

        foreach (var ((from, to), allowedSources) in ExpectedTable)
        {
            foreach (var source in allSources)
            {
                var expected = allowedSources.Contains(source);
                Assert.Equal(expected, OrderStateMachine.IsAllowed(source, from, to));
            }
        }
    }

    [Fact]
    public void EnsureAllowed_InvalidTransition_ThrowsInvalidTransition()
    {
        var allStatuses = Enum.GetValues<OrderStatus>();
        var allSources = Enum.GetValues<TransitionSource>();

        foreach (var from in allStatuses)
        {
            foreach (var to in allStatuses)
            {
                if (ExpectedTable.ContainsKey((from, to)))
                {
                    continue;
                }

                foreach (var source in allSources)
                {
                    var ex = Assert.Throws<DomainException>(() =>
                        OrderStateMachine.EnsureAllowed(from, to, source));
                    Assert.Equal(ErrorCode.InvalidTransition, ex.Code);
                }
            }
        }
    }

    [Fact]
    public void EnsureAllowed_ValidTransition_EnforcesAllowedSources()
    {
        var allSources = Enum.GetValues<TransitionSource>();

        foreach (var ((from, to), allowedSources) in ExpectedTable)
        {
            foreach (var source in allSources)
            {
                if (allowedSources.Contains(source))
                {
                    OrderStateMachine.EnsureAllowed(from, to, source);
                }
                else
                {
                    var ex = Assert.Throws<DomainException>(() =>
                        OrderStateMachine.EnsureAllowed(from, to, source));
                    Assert.Equal(ErrorCode.ForbiddenTransition, ex.Code);
                }
            }
        }
    }

    [Theory]
    [InlineData(OrderStatus.Cancelled)]
    [InlineData(OrderStatus.Refunded)]
    public void NextStatuses_TerminalStates_AreEmpty(OrderStatus terminalStatus)
    {
        Assert.Empty(OrderStateMachine.NextStatuses(terminalStatus));
    }
}
