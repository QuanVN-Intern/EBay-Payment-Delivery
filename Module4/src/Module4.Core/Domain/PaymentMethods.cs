namespace Module4.Core.Domain;

public static class PaymentMethods
{
    public const string PayPal = "PayPal";
    public const string Cod = "COD";

    public static bool IsValid(string? v) =>
        string.Equals(v, PayPal, StringComparison.Ordinal)
        || string.Equals(v, Cod, StringComparison.Ordinal);
}
