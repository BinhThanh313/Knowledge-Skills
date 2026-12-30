using DesignPatterns.Strategy;

namespace DesignPatterns.Tests.Strategy;

public class ExerciseTests
{
    [Theory]
    [InlineData(1, 12_000)]
    [InlineData(3, 36_000)]
    [InlineData(4, 40_000)]
    [InlineData(100, 40_000)]
    public void Delivery_PriceStopsAt40000(int kg, int expectedPrice)
    {
        var order = new Order();

        int fee = order.GetDeliveryPrice(kg, new DeliveryWithPriceLimit());

        Assert.Equal(expectedPrice, fee);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Delivery_WeightMustBePositive(int kg)
    {
        var delivery = new DeliveryWithPriceLimit();

        Assert.Throws<ArgumentOutOfRangeException>(() => delivery.GetPrice(kg));
    }
}
