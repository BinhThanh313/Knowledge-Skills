using DesignPatterns.Strategy;

namespace DesignPatterns.Tests.Strategy;

public class DiscountStrategyTests
{
    private const decimal ShippingFee = 15_000;

    [Theory]
    [InlineData(100_000, 10_000)]
    [InlineData(500_000, 50_000)]   // vừa chạm trần
    [InlineData(500_010, 50_000)]   // vượt trần
    public void CalculateDiscount_TenPercent_IsCapped(decimal subtotal, decimal expected) =>
        Assert.Equal(expected, new TenPercentDiscount().CalculateDiscount(subtotal, ShippingFee));

    [Theory]
    [InlineData(199_999, 0)]
    [InlineData(200_000, 20_000)]
    public void CalculateDiscount_Flat_AppliesFromMinimum(decimal subtotal, decimal expected) =>
        Assert.Equal(expected, new FlatDiscount().CalculateDiscount(subtotal, ShippingFee));

    [Fact]
    public void CalculateDiscount_FreeShipping_EqualsShippingFee() =>
        Assert.Equal(ShippingFee, new FreeShippingDiscount().CalculateDiscount(100_000, ShippingFee));

    [Fact]
    public void CalculateDiscount_NoDiscount_IsZero() =>
        Assert.Equal(0, new NoDiscount().CalculateDiscount(100_000, ShippingFee));
}

public class DiscountFactoryTests
{
    [Theory]
    [InlineData("PERCENT10", typeof(TenPercentDiscount))]
    [InlineData("flat20k", typeof(FlatDiscount))]
    [InlineData("FREESHIP", typeof(FreeShippingDiscount))]
    [InlineData(null, typeof(NoDiscount))]
    [InlineData("", typeof(NoDiscount))]
    public void FromCode_KnownOrMissingCode_ReturnsMatchingStrategy(string? code, Type expected) =>
        Assert.IsType(expected, DiscountFactory.FromCode(code));

    [Fact]
    public void FromCode_UnknownCode_Throws() =>
        Assert.Throws<ArgumentException>(() => DiscountFactory.FromCode("SALE99"));
}

public class DiscountedCheckoutTests
{
    private sealed class FixedFee(decimal fee) : IShippingStrategy
    {
        public decimal CalculateFee(Order order) => fee;
    }

    private sealed class FixedDiscount(decimal discount) : IDiscountStrategy
    {
        public decimal CalculateDiscount(decimal subtotal, decimal shippingFee) => discount;
    }

    [Theory]
    [InlineData(30_000, 80_000)]    // 100.000 + 10.000 - 30.000
    [InlineData(999_999, 0)]        // giảm nhiều hơn tổng: không âm
    public void Total_WithDiscount_IsNeverNegative(decimal discount, decimal expected)
    {
        var checkout = new DiscountedCheckout(new FixedFee(10_000), new FixedDiscount(discount));
        Assert.Equal(expected, checkout.Total(new Order(100_000, 1)));
    }
}
