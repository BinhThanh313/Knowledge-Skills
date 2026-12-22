# Strategy

**Nhóm:** Behavioral · **Ý định:** Định nghĩa một họ thuật toán, đóng gói từng cái, và cho phép **thay thế lẫn nhau lúc chạy**.

[← Danh sách pattern](README.md)

---

## Output 1: Ví dụ thực tế, code mẫu, unit test

### Vấn đề

Shop online tính phí giao hàng theo nhiều cách. Viết kiểu `if-else`:

```csharp
decimal CalculateFee(Order order, string method)
{
    if (method == "standard") return 15_000 + order.WeightKg * 5_000;
    if (method == "express")  return 40_000 + order.WeightKg * 10_000;
    if (method == "free")     return 0;
    throw new ArgumentException(method);
}
```

Thêm cách giao mới → sửa hàm này (vi phạm **OCP**), hàm phình to, khó test riêng từng cách.

### Ví dụ đời thực

Google Maps: cùng điểm đi và điểm đến, chọn **ô tô / xe máy / đi bộ** thì *cách tìm đường* khác nhau.

### Sơ đồ

```mermaid
classDiagram
    class IShippingStrategy {
        <<interface>>
        +CalculateFee(Order order) decimal
    }
    class StandardShipping
    class ExpressShipping
    class Checkout {
        -IShippingStrategy shipping
        +Total(Order order) decimal
    }
    IShippingStrategy <|.. StandardShipping
    IShippingStrategy <|.. ExpressShipping
    Checkout o--> IShippingStrategy
```

**Thành phần:** `Strategy` (interface), `ConcreteStrategy` (các cách cụ thể), `Context` (nơi dùng strategy, chỉ biết interface).

### Code mẫu

```csharp
public record Order(decimal Subtotal, decimal WeightKg);

public interface IShippingStrategy
{
    decimal CalculateFee(Order order);
}

public class StandardShipping : IShippingStrategy
{
    public decimal CalculateFee(Order o) => 15_000 + o.WeightKg * 5_000;
}

public class ExpressShipping : IShippingStrategy
{
    public decimal CalculateFee(Order o) => 40_000 + o.WeightKg * 10_000;
}

public class Checkout(IShippingStrategy shipping)
{
    public decimal Total(Order o) => o.Subtotal + shipping.CalculateFee(o);
}

// Sử dụng: đổi strategy mà không sửa Checkout
var total = new Checkout(new ExpressShipping()).Total(new Order(100_000, 1));
```

Code chạy được: [`src/DesignPatterns/Strategy/`](../src/DesignPatterns/Strategy/)

### Unit test

Test **từng strategy riêng** và test **context bằng strategy giả**:

```csharp
[Fact]
public void Express_ChargesBasePlusPerKg()
{
    var strategy = new ExpressShipping();               // Arrange
    var fee = strategy.CalculateFee(new Order(0, 2));   // Act
    Assert.Equal(60_000, fee);                          // Assert
}

private class FixedFee(decimal fee) : IShippingStrategy
{
    public decimal CalculateFee(Order o) => fee;
}

[Fact]
public void Checkout_AddsFeeToSubtotal()
{
    var checkout = new Checkout(new FixedFee(10_000));
    Assert.Equal(110_000, checkout.Total(new Order(100_000, 1)));
}
```

### Ưu / nhược

| Ưu | Nhược |
|----|-------|
| Thêm thuật toán mới không sửa code cũ (OCP) | Nhiều class nhỏ |
| Đổi thuật toán lúc chạy | Client phải biết chọn strategy nào |
| Test từng thuật toán độc lập | Thừa nếu chỉ có 2 nhánh cố định |

**Không nên dùng khi:** chỉ 2 nhánh và gần như không thêm; strategy chỉ có một hàm không trạng thái (dùng `Func<Order, decimal>` gọn hơn).

---

## Output 2: Ví dụ trong .NET

| Nơi dùng | Strategy | Context |
|----------|----------|---------|
| Sắp xếp | `IComparer<T>` | `List<T>.Sort`, `OrderBy` |
| So sánh khóa | `IEqualityComparer<T>` (`StringComparer.OrdinalIgnoreCase`) | `Dictionary`, `HashSet` |
| Đặt tên JSON | `JsonNamingPolicy` (`CamelCase`, `SnakeCaseLower`) | `JsonSerializer` |
| Xác thực | `IAuthenticationHandler` (JWT, Cookie) | ASP.NET Core chọn theo scheme |

```csharp
var dict = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
dict["Hanoi"] = 1;
dict.ContainsKey("HANOI");  // true: đổi strategy so sánh là đổi hành vi

var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };
JsonSerializer.Serialize(new { OrderId = 1 }, options);  // {"order_id":1}
```

**Chọn strategy qua DI (.NET 8 keyed services):**

```csharp
builder.Services.AddKeyedSingleton<IShippingStrategy, StandardShipping>("standard");
builder.Services.AddKeyedSingleton<IShippingStrategy, ExpressShipping>("express");

var strategy = serviceProvider.GetRequiredKeyedService<IShippingStrategy>("express");
```

---

## Output 3: Bài tập nâng cao

**Đề:** Thêm **mã giảm giá** cho `Checkout`:

| Mã | Quy tắc |
|----|---------|
| `PERCENT10` | Giảm 10% subtotal, tối đa 50.000đ |
| `FLAT20K` | Giảm 20.000đ cho đơn từ 200.000đ |
| `FREESHIP` | Miễn phí giao hàng |
| (không mã) | Không giảm |

**Yêu cầu:**
- [ ] `IDiscountStrategy` + mỗi mã một class
- [ ] `Checkout` nhận cả `IShippingStrategy` và `IDiscountStrategy`
- [ ] `DiscountFactory.FromCode(string? code)`; mã sai → `ArgumentException`
- [ ] Tổng tiền không bao giờ âm
- [ ] Unit test: từng strategy, factory, các biên (đúng 200.000đ, chạm trần 50.000đ)

<details><summary>Gợi ý</summary>

Strategy nhận cả bảng giá để `FREESHIP` xóa được phí ship:

```csharp
public record PriceBreakdown(decimal Subtotal, decimal ShippingFee);
public interface IDiscountStrategy { PriceBreakdown Apply(PriceBreakdown price); }
```

Không mã → class `NoDiscount` trả nguyên giá (Null Object), tránh `null`.
</details>
