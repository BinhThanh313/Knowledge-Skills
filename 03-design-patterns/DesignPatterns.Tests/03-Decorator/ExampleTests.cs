using DesignPatterns.Decorator;

namespace DesignPatterns.Tests.Decorator;

public class ExampleTests
{
    [Fact]
    public void Milk_Adds5000()
    {
        var latte = new WithMilk(new Coffee());

        Assert.Equal(25_000, latte.Price());
    }

    [Fact]
    public void DoubleMilk_ChargesTwice()
    {
        var drink = new WithMilk(new WithMilk(new Coffee()));

        Assert.Equal(30_000, drink.Price());
    }
}
