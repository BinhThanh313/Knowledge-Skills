namespace DesignPatterns.Decorator;

public interface IDrink
{
    int Price();
}

public class Coffee : IDrink
{
    public int Price() => 20_000;
}

public class WithMilk : IDrink
{
    private readonly IDrink drink;

    public WithMilk(IDrink drink)
    {
        this.drink = drink;
    }

    public int Price() => drink.Price() + 5_000;
}

public static class Example
{
    public static string Run()
    {
        var coffee = new Coffee();
        var coffeeWithMilk = new WithMilk(coffee);
        return $"Cà phê {coffee.Price()} đ | Thêm sữa {coffeeWithMilk.Price()} đ";
    }
}
