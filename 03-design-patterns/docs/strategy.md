# Strategy

Nhóm: Behavioral. Ý định: đóng gói các thuật toán trong một họ để thay thế lẫn nhau lúc chạy.

## Vấn đề
Tính phí giao hàng bằng `if-else`: thêm cách giao mới phải sửa hàm cũ (vi phạm OCP) và khó test riêng từng cách. Ví dụ đời thực: Google Maps chọn ô tô, xe máy hay đi bộ cho cùng lộ trình.

```csharp
decimal CalculateFee(Order o, string method) => method switch {
    "standard" => 15_000 + o.WeightKg * 5_000,
    "express"  => 40_000 + o.WeightKg * 10_000,
    _ => throw new ArgumentException(method)
};
```

![Bản đồ chọn phương tiện và Checkout chọn cách tính phí](images/strategy.svg)

| Vai trò | Đời thực | Trong code |
| --- | --- | --- |
| Context | Ứng dụng bản đồ | `Checkout` |
| Strategy | "Cách đi" | `IShippingStrategy` |
| Concrete Strategy | Ô tô, xe máy, đi bộ | `StandardShipping`, `ExpressShipping`, `FreeShipping` |

## Sơ đồ

```mermaid
classDiagram
    class IShippingStrategy {
        <<interface>>
        +CalculateFee(Order) decimal
    }
    class Checkout {
        -IShippingStrategy shipping
        +Total(Order) decimal
    }
    IShippingStrategy <|.. StandardShipping
    IShippingStrategy <|.. ExpressShipping
    Checkout o--> IShippingStrategy
```

## Code

```csharp
public interface IShippingStrategy
{
    decimal CalculateFee(Order order);
}

public sealed class StandardShipping : IShippingStrategy
{
    private const decimal BaseFee = 15_000m;
    private const decimal FeePerKg = 5_000m;

    public decimal CalculateFee(Order order) => BaseFee + order.WeightKg * FeePerKg;
}

public sealed class FreeShipping(decimal threshold, IShippingStrategy fallback) : IShippingStrategy
{
    public decimal CalculateFee(Order order) =>
        order.Subtotal >= threshold ? 0m : fallback.CalculateFee(order);
}

public sealed class Checkout(IShippingStrategy shipping)
{
    public decimal Total(Order order) => order.Subtotal + shipping.CalculateFee(order);
}
```

Code chạy được: [`Strategy/Shipping.cs`](../src/DesignPatterns/Strategy/Shipping.cs)

## Unit test

Test hai phần tách rời: từng strategy với số thật, và `Checkout` với strategy giả để không phụ thuộc công thức phí.

```csharp
[Theory]
[InlineData(0, 40_000)]
[InlineData(2, 60_000)]
public void CalculateFee_Express_ReturnsBasePlusPerKg(decimal weightKg, decimal expected) =>
    Assert.Equal(expected, new ExpressShipping().CalculateFee(new Order(100_000, weightKg)));

private sealed class FixedFee(decimal fee) : IShippingStrategy
{
    public decimal CalculateFee(Order order) => fee;
}

[Fact]
public void Total_AnyStrategy_AddsFeeToSubtotal()
{
    var checkout = new Checkout(new FixedFee(10_000));
    Assert.Equal(110_000, checkout.Total(new Order(100_000, 1)));
}
```

Test đầy đủ: [`Strategy/ShippingTests.cs`](../src/DesignPatterns.Tests/Strategy/ShippingTests.cs). Chạy riêng phần này (từ thư mục `03-design-patterns`):

```bash
dotnet test src/DesignPatterns.sln --filter "FullyQualifiedName~Tests.Strategy"
```

## Ưu / nhược

| Ưu | Nhược |
| --- | --- |
| Thêm thuật toán không sửa code cũ (OCP) | Sinh thêm nhiều class nhỏ |
| Đổi thuật toán lúc chạy, test độc lập | Client phải biết chọn strategy nào |

Không dùng khi: chỉ có 2 nhánh cố định hoặc strategy chỉ là một hàm không trạng thái (dùng `Func<Order, decimal>`).

## Trong .NET
- `IComparer<T>` (`List<T>.Sort`, `OrderBy`), `IEqualityComparer<T>` (`Dictionary`, `HashSet`).
- `JsonNamingPolicy` (`JsonSerializer`), `IAuthenticationHandler` (ASP.NET Core).
- DI với .NET 8 keyed services: `AddKeyedSingleton<IShippingStrategy, ExpressShipping>("express")`.

Ví dụ: `List<T>.Sort` giữ thuật toán sắp xếp, còn cách so sánh là strategy truyền vào.

```csharp
private sealed class ByWeight : IComparer<Order>
{
    public int Compare(Order? x, Order? y) => Nullable.Compare(x?.WeightKg, y?.WeightKg);
}

orders.Sort(new ByWeight());
```

Đổi `JsonNamingPolicy` thì cùng một object ra `weightKg` hoặc `weight_kg` mà không sửa class.

Test cho các ví dụ: [`Strategy/DotNetStrategyTests.cs`](../src/DesignPatterns.Tests/Strategy/DotNetStrategyTests.cs)

## Bài tập nâng cao
Thêm mã giảm giá cho `Checkout`: `PERCENT10` (giảm 10% subtotal, tối đa 50.000đ), `FLAT20K` (giảm 20.000đ cho đơn từ 200.000đ), `FREESHIP` (miễn phí ship), không mã (không giảm).
- Tạo `IDiscountStrategy` với mỗi mã một class; `Checkout` nhận cả `IShippingStrategy` và `IDiscountStrategy`.
- Tạo `DiscountFactory.FromCode(string? code)`; mã sai ném `ArgumentException`.
- Tổng tiền không bao giờ âm.
- Viết unit test cho từng strategy, factory và các biên (200.000đ, trần 50.000đ).

<details>
<summary>Lời giải</summary>

- Code: [`Strategy/Discounts.cs`](../src/DesignPatterns/Strategy/Discounts.cs)
- Test: [`Strategy/DiscountTests.cs`](../src/DesignPatterns.Tests/Strategy/DiscountTests.cs)

```csharp
public sealed class DiscountedCheckout(IShippingStrategy shipping, IDiscountStrategy discount)
{
    public decimal Total(Order order)
    {
        var fee = shipping.CalculateFee(order);
        var total = order.Subtotal + fee - discount.CalculateDiscount(order.Subtotal, fee);
        return Math.Max(0m, total);
    }
}
```

Điểm cần chú ý:
- Lời giải dùng class mới `DiscountedCheckout` để giữ nguyên `Checkout` của phần mẫu.
- `IDiscountStrategy` nhận cả phí ship, nhờ vậy `FREESHIP` cũng chỉ là một strategy, không cần `if` riêng.
- Factory dùng dictionary: thêm mã mới là thêm một dòng.

</details>
