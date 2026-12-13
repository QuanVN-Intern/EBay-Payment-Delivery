namespace Module4.Core.Options;

public class CheckoutOptions
{
    public const string SectionName = "Checkout";

    public int PaymentTimeoutMinutes { get; set; } = 1;

    public decimal CodDepositPercent { get; set; } = 20;

    public int MaxQuantityPerLine { get; set; } = 99;
}
