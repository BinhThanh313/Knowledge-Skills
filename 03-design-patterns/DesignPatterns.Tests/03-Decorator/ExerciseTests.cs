using DesignPatterns.Decorator;

namespace DesignPatterns.Tests.Decorator;

public class ExerciseTests
{
    [Fact]
    public void IceCream_KeepsBasePrice()
    {
        var coffee = new Coffee();
        var coffeeWithIceCream = new WithIceCream(coffee);

        Assert.Equal(28_000, coffeeWithIceCream.Price());
        Assert.Equal(20_000, coffee.Price());
    }

    [Fact]
    public void MilkAndIceCream_OrderDoesNotChangePrice()
    {
        var milkFirst = new WithMilk(new WithIceCream(new Coffee()));
        var iceCreamFirst = new WithIceCream(new WithMilk(new Coffee()));

        Assert.Equal(33_000, milkFirst.Price());
        Assert.Equal(milkFirst.Price(), iceCreamFirst.Price());
    }
}
