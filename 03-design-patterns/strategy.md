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
public record Order(decimal Subtotal, decimal WeightKg);
public interface IShippingStrategy { decimal CalculateFee(Order order); }
public class StandardShipping : IShippingStrategy { public decimal CalculateFee(Order o) => 15_000 + o.WeightKg * 5_000; }
public class ExpressShipping : IShippingStrategy { public decimal CalculateFee(Order o) => 40_000 + o.WeightKg * 10_000; }
public class Checkout(IShippingStrategy shipping) { public decimal Total(Order o) => o.Subtotal + shipping.CalculateFee(o); }
```

Code chạy được: [`src/DesignPatterns/Strategy/`](src/DesignPatterns/Strategy/)

## Unit test

```csharp
[Fact]
public void Express_ChargesBasePlusPerKg()
    => Assert.Equal(60_000, new ExpressShipping().CalculateFee(new Order(0, 2)));

private class FixedFee(decimal fee) : IShippingStrategy {
    public decimal CalculateFee(Order o) => fee;
}
[Fact]
public void Checkout_AddsFeeToSubtotal()
    => Assert.Equal(110_000, new Checkout(new FixedFee(10_000)).Total(new Order(100_000, 1)));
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

## Bài tập
Thêm mã giảm giá cho `Checkout`: `PERCENT10` (giảm 10% subtotal, tối đa 50.000đ), `FLAT20K` (giảm 20.000đ cho đơn từ 200.000đ), `FREESHIP` (miễn phí ship), không mã (không giảm).
- Tạo `IDiscountStrategy` với mỗi mã một class; `Checkout` nhận cả `IShippingStrategy` và `IDiscountStrategy`.
- Tạo `DiscountFactory.FromCode(string? code)`; mã sai ném `ArgumentException`.
- Tổng tiền không bao giờ âm.
- Viết unit test cho từng strategy, factory và các biên (200.000đ, trần 50.000đ).
