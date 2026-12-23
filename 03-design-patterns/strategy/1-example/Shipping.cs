namespace DesignPatterns.Strategy;

public sealed record Order(decimal Subtotal, decimal WeightKg);

public interface IShippingStrategy
{
    decimal CalculateFee(Order order);
}

public sealed class StandardShipping : IShippingStrategy
{
    private const decimal BaseFee = 15_000m;
    private const decimal FeePerKg = 5_000m;

    public decimal CalculateFee(Order order) => BaseFee + order.WeightKg * FeePerKg;
}

public sealed class ExpressShipping : IShippingStrategy
{
    private const decimal BaseFee = 40_000m;
    private const decimal FeePerKg = 10_000m;

    public decimal CalculateFee(Order order) => BaseFee + order.WeightKg * FeePerKg;
}

/// <summary>Miễn phí cho đơn từ ngưỡng trở lên, dưới ngưỡng thì dùng strategy dự phòng.</summary>
public sealed class FreeShipping(decimal threshold, IShippingStrategy fallback) : IShippingStrategy
{
    public decimal CalculateFee(Order order) =>
        order.Subtotal >= threshold ? 0m : fallback.CalculateFee(order);
}

public sealed class Checkout(IShippingStrategy shipping)
{
    public decimal Total(Order order) => order.Subtotal + shipping.CalculateFee(order);
}
