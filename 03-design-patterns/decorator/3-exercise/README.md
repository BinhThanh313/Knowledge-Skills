# Decorator: bài tập nâng cao

Hệ thống tính giá đồ uống (`IBeverage` gồm `Description` và `Cost()`):
- Gốc: `MilkTea` (30.000đ), `Coffee` (25.000đ). Topping: `Pearl` (+5.000đ), `CheeseFoam` (+10.000đ), `ExtraShot` (+8.000đ, chỉ cho Coffee, sai thì ném lỗi).
- `SizeL` tăng 20% tổng giá hiện tại; tối đa 3 topping mỗi ly.
- Viết unit test mọi quy tắc và chứng minh `SizeL(Pearl(MilkTea))` khác `Pearl(SizeL(MilkTea))`.

Được thêm thuộc tính vào `IBeverage` nếu cần để kiểm tra quy tắc topping.

<details>
<summary>Lời giải</summary>

- Code: [`Beverages.cs`](Beverages.cs)
- Test: [`BeverageTests.cs`](BeverageTests.cs)

```csharp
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
```

Điểm cần chú ý:
- Quy tắc chung (cộng tiền, tối đa 3 topping) nằm ở `Topping`, mỗi topping chỉ còn một dòng.
- `IBeverage` có thêm `ToppingCount` và `AllowsExtraShot`. Nếu kiểm tra bằng `inner is Coffee` thì sẽ sai ngay khi ly cà phê đã được bọc một lớp khác.
- `SizeL` tăng 20% trên những gì nó bọc: `SizeL(Pearl(MilkTea))` = 42.000đ, `Pearl(SizeL(MilkTea))` = 41.000đ.

</details>
