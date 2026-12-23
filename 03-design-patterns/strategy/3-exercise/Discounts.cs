namespace DesignPatterns.Strategy;

public interface IDiscountStrategy
{
    decimal CalculateDiscount(decimal subtotal, decimal shippingFee);
}

public sealed class NoDiscount : IDiscountStrategy
{
    public decimal CalculateDiscount(decimal subtotal, decimal shippingFee) => 0m;
}

public sealed class TenPercentDiscount : IDiscountStrategy
{
    private const decimal Rate = 0.1m;
    private const decimal MaxDiscount = 50_000m;

    public decimal CalculateDiscount(decimal subtotal, decimal shippingFee) =>
        Math.Min(subtotal * Rate, MaxDiscount);
}

public sealed class FlatDiscount : IDiscountStrategy
{
    private const decimal Amount = 20_000m;
    private const decimal MinSubtotal = 200_000m;

    public decimal CalculateDiscount(decimal subtotal, decimal shippingFee) =>
        subtotal >= MinSubtotal ? Amount : 0m;
}

public sealed class FreeShippingDiscount : IDiscountStrategy
{
    public decimal CalculateDiscount(decimal subtotal, decimal shippingFee) => shippingFee;
}

public static class DiscountFactory
{
    private static readonly Dictionary<string, IDiscountStrategy> Discounts = new(StringComparer.OrdinalIgnoreCase)
    {
        ["PERCENT10"] = new TenPercentDiscount(),
        ["FLAT20K"] = new FlatDiscount(),
        ["FREESHIP"] = new FreeShippingDiscount(),
    };

    public static IDiscountStrategy FromCode(string? code)
    {
        if (string.IsNullOrWhiteSpace(code)) return new NoDiscount();

        return Discounts.TryGetValue(code, out var discount)
            ? discount
            : throw new ArgumentException($"Mã giảm giá '{code}' không hợp lệ.", nameof(code));
    }
}

/// <summary>Kết hợp hai strategy độc lập: cách giao hàng và cách giảm giá.</summary>
public sealed class DiscountedCheckout(IShippingStrategy shipping, IDiscountStrategy discount)
{
    public decimal Total(Order order)
    {
        var fee = shipping.CalculateFee(order);
        var total = order.Subtotal + fee - discount.CalculateDiscount(order.Subtotal, fee);
        return Math.Max(0m, total);
    }
}
