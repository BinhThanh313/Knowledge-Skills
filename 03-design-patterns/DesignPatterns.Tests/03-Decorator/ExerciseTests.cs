using DesignPatterns.Decorator;

namespace DesignPatterns.Tests.Decorator;

public class ExerciseTests
{
    [Fact]
    public void IceCream_DoesNotChangeOriginal()
    {
        var coffee = new Coffee();
        var special = new WithIceCream(coffee);

        Assert.Equal(28_000, special.Price());
        Assert.Equal(20_000, coffee.Price());
    }

    [Fact]
    public void Toppings_CanBeAddedInEitherOrder()
    {
        var first = new WithMilk(new WithIceCream(new Coffee()));
        var second = new WithIceCream(new WithMilk(new Coffee()));

        Assert.Equal(33_000, first.Price());
        Assert.Equal(first.Price(), second.Price());
    }
}
