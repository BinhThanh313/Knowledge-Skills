# Strategy: ví dụ thực tế

## Vấn đề

Tính phí giao hàng bằng `if-else`: thêm cách giao mới phải sửa hàm cũ (vi phạm OCP) và khó test riêng từng cách. Ví dụ đời thực: Google Maps chọn ô tô, xe máy hay đi bộ cho cùng lộ trình.

```csharp
decimal CalculateFee(Order o, string method) => method switch {
    "standard" => 15_000 + o.WeightKg * 5_000,
    "express"  => 40_000 + o.WeightKg * 10_000,
    _ => throw new ArgumentException(method)
};
```

![Bản đồ chọn phương tiện và Checkout chọn cách tính phí](strategy.svg)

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

Code chạy được: [`Shipping.cs`](Shipping.cs)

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

Test đầy đủ: [`ShippingTests.cs`](ShippingTests.cs). Chạy riêng phần này (từ thư mục `03-design-patterns`):

```bash
dotnet test --filter "FullyQualifiedName~Tests.Strategy"
```
