namespace Module4.Core;

public static class Money
{
    public static decimal Round(decimal v) =>
        Math.Round(v, 2, MidpointRounding.AwayFromZero);
}
