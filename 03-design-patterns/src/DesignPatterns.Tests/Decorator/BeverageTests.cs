using DesignPatterns.Decorator;

namespace DesignPatterns.Tests.Decorator;

public class BeverageTests
{
    [Fact]
    public void Cost_BaseBeverages_ReturnBasePrice()
    {
        Assert.Equal(30_000, new MilkTea().Cost());
        Assert.Equal(25_000, new Coffee().Cost());
    }

    [Fact]
    public void Cost_EachTopping_AddsItsPrice()
    {
        Assert.Equal(35_000, new Pearl(new MilkTea()).Cost());
        Assert.Equal(40_000, new CheeseFoam(new MilkTea()).Cost());
        Assert.Equal(33_000, new ExtraShot(new Coffee()).Cost());
    }

    [Fact]
    public void Description_ManyLayers_ListsThemInWrappingOrder() =>
        Assert.Equal(
            "Trà sữa + trân châu + kem phô mai (size L)",
            new SizeL(new CheeseFoam(new Pearl(new MilkTea()))).Description);

    [Fact]
    public void Cost_SizeLOutsideOrInsideTopping_Differs()
    {
        Assert.Equal(42_000, new SizeL(new Pearl(new MilkTea())).Cost()); // (30.000 + 5.000) x 1,2
        Assert.Equal(41_000, new Pearl(new SizeL(new MilkTea())).Cost()); // 30.000 x 1,2 + 5.000
    }

    [Fact]
    public void ExtraShot_OnMilkTea_Throws() =>
        Assert.Throws<InvalidOperationException>(() => new ExtraShot(new MilkTea()));

    [Fact]
    public void ExtraShot_OnCoffeeWithOtherLayers_IsAllowed() =>
        Assert.Equal(2, new ExtraShot(new SizeL(new Pearl(new Coffee()))).ToppingCount);

    [Fact]
    public void Topping_FourthOne_Throws()
    {
        // SizeL nằm giữa không được tính là topping và không làm mất số đếm.
        var threeToppings = new Pearl(new SizeL(new Pearl(new Pearl(new MilkTea()))));
        Assert.Equal(Topping.MaxToppings, threeToppings.ToppingCount);
        Assert.Throws<InvalidOperationException>(() => new CheeseFoam(threeToppings));
    }
}
