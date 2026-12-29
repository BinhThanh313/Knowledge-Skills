using DesignPatterns.Strategy;

namespace DesignPatterns.Tests.Strategy;

public class ExerciseTests
{
    [Theory]
    [InlineData(1, 12_000)]
    [InlineData(3, 36_000)]
    [InlineData(4, 40_000)]
    [InlineData(100, 40_000)]
    public void CappedShipping_RespectsPriceLimit(int kilograms, int expected)
    {
        var checkout = new Checkout();

        int fee = checkout.ShippingFee(kilograms, new CappedShipping());

        Assert.Equal(expected, fee);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void CappedShipping_RejectsInvalidWeight(int kilograms)
    {
        var shipping = new CappedShipping();

        Assert.Throws<ArgumentOutOfRangeException>(() => shipping.Fee(kilograms));
    }
}
