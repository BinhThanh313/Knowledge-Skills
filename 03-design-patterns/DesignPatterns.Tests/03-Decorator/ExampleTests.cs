using DesignPatterns.Decorator;

namespace DesignPatterns.Tests.Decorator;

public class ExampleTests
{
    [Fact]
    public void Milk_Adds5000()
    {
        var coffeeWithMilk = new WithMilk(new Coffee());

        Assert.Equal(25_000, coffeeWithMilk.Price());
    }

    [Fact]
    public void TwoMilkServings_Add10000()
    {
        var doubleMilk = new WithMilk(new WithMilk(new Coffee()));

        Assert.Equal(30_000, doubleMilk.Price());
    }
}
