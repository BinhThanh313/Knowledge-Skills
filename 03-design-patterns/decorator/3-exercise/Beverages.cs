namespace DesignPatterns.Decorator;

public interface IBeverage
{
    string Description { get; }
    int ToppingCount { get; }
    bool AllowsExtraShot { get; }
    decimal Cost();
}

public sealed class MilkTea : IBeverage
{
    private const decimal Price = 30_000m;

    public string Description => "Trà sữa";
    public int ToppingCount => 0;
    public bool AllowsExtraShot => false;
    public decimal Cost() => Price;
}

public sealed class Coffee : IBeverage
{
    private const decimal Price = 25_000m;

    public string Description => "Cà phê";
    public int ToppingCount => 0;
    public bool AllowsExtraShot => true;
    public decimal Cost() => Price;
}

/// <summary>Decorator gốc của mọi topping: cộng tiền, cộng mô tả và giữ giới hạn số topping.</summary>
public abstract class Topping : IBeverage
{
    public const int MaxToppings = 3;

    private readonly IBeverage _inner;
    private readonly string _name;
    private readonly decimal _price;

    protected Topping(IBeverage inner, string name, decimal price)
    {
        if (inner.ToppingCount >= MaxToppings)
            throw new InvalidOperationException($"Mỗi ly tối đa {MaxToppings} topping.");

        (_inner, _name, _price) = (inner, name, price);
    }

    public string Description => $"{_inner.Description} + {_name}";
    public int ToppingCount => _inner.ToppingCount + 1;
    public bool AllowsExtraShot => _inner.AllowsExtraShot;
    public decimal Cost() => _inner.Cost() + _price;
}

public sealed class Pearl(IBeverage inner) : Topping(inner, "trân châu", 5_000m);

public sealed class CheeseFoam(IBeverage inner) : Topping(inner, "kem phô mai", 10_000m);

public sealed class ExtraShot(IBeverage inner) : Topping(RequireCoffee(inner), "extra shot", 8_000m)
{
    private static IBeverage RequireCoffee(IBeverage beverage) =>
        beverage.AllowsExtraShot
            ? beverage
            : throw new InvalidOperationException("Extra shot chỉ dùng cho cà phê.");
}

/// <summary>Tăng 20% trên giá của những gì nó bọc, nên vị trí bọc ảnh hưởng tới tổng tiền.</summary>
public sealed class SizeL(IBeverage inner) : IBeverage
{
    private const decimal PriceMultiplier = 1.2m;

    public string Description => $"{inner.Description} (size L)";
    public int ToppingCount => inner.ToppingCount;
    public bool AllowsExtraShot => inner.AllowsExtraShot;
    public decimal Cost() => inner.Cost() * PriceMultiplier;
}
