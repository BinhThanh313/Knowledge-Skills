using DesignPatterns.Strategy;

namespace DesignPatterns.Tests.Strategy;

public class ShippingStrategyTests
{
    [Theory]
    [InlineData(0, 15_000)]
    [InlineData(2, 25_000)]
    public void Standard_charges_base_plus_per_kg(decimal weightKg, decimal expected) =>
        Assert.Equal(expected, new StandardShipping().CalculateFee(new Order(100_000, weightKg)));

    [Theory]
    [InlineData(0, 40_000)]
    [InlineData(2, 60_000)]
    public void Express_charges_base_plus_per_kg(decimal weightKg, decimal expected) =>
        Assert.Equal(expected, new ExpressShipping().CalculateFee(new Order(100_000, weightKg)));

    [Theory]
    [InlineData(500_000, 0)]        // đúng ngưỡng: miễn phí
    [InlineData(499_999, 20_000)]   // dưới ngưỡng: dùng strategy dự phòng
    public void Free_shipping_applies_from_threshold(decimal subtotal, decimal expected)
    {
        var strategy = new FreeShipping(threshold: 500_000, fallback: new StandardShipping());
        Assert.Equal(expected, strategy.CalculateFee(new Order(subtotal, WeightKg: 1)));
    }
}

public class CheckoutTests
{
    /// <summary>Strategy giả: cô lập Checkout khỏi công thức tính phí thật.</summary>
    private sealed class FixedFee(decimal fee) : IShippingStrategy
    {
        public decimal CalculateFee(Order order) => fee;
    }

    [Fact]
    public void Total_adds_fee_from_strategy_to_subtotal()
    {
        var checkout = new Checkout(new FixedFee(10_000));
        Assert.Equal(110_000, checkout.Total(new Order(100_000, 1)));
    }

    [Fact]
    public void Swapping_strategy_changes_total_without_changing_checkout()
    {
        var order = new Order(100_000, 1);
        Assert.Equal(120_000, new Checkout(new StandardShipping()).Total(order));
        Assert.Equal(150_000, new Checkout(new ExpressShipping()).Total(order));
    }
}
