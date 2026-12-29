namespace DesignPatterns.Decorator;

public class WithIceCream : IDrink
{
    private readonly IDrink drink;

    public WithIceCream(IDrink drink)
    {
        this.drink = drink;
    }

    public int Price() => drink.Price() + 8_000;
}
