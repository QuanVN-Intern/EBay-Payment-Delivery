using Module4.Core;

namespace Module4.Tests.Core;

public class MoneyTests
{
    [Fact]
    public void Round_HalfwayAboveZero_RoundsAwayFromZero()
    {
        Assert.Equal(1.01m, Money.Round(1.005m));
    }

    [Fact]
    public void Round_BelowHalfway_RoundsTowardZero()
    {
        Assert.Equal(2.00m, Money.Round(2.004m));
    }

    [Fact]
    public void Round_HalfwayBelowZero_RoundsAwayFromZero()
    {
        Assert.Equal(-1.01m, Money.Round(-1.005m));
    }

    [Fact]
    public void Round_Zero_StaysZero()
    {
        Assert.Equal(0m, Money.Round(0m));
    }
}
