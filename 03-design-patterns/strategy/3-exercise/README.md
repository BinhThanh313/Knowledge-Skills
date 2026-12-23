# Strategy: bài tập nâng cao

Thêm mã giảm giá cho `Checkout`: `PERCENT10` (giảm 10% subtotal, tối đa 50.000đ), `FLAT20K` (giảm 20.000đ cho đơn từ 200.000đ), `FREESHIP` (miễn phí ship), không mã (không giảm).
- Tạo `IDiscountStrategy` với mỗi mã một class; `Checkout` nhận cả `IShippingStrategy` và `IDiscountStrategy`.
- Tạo `DiscountFactory.FromCode(string? code)`; mã sai ném `ArgumentException`.
- Tổng tiền không bao giờ âm.
- Viết unit test cho từng strategy, factory và các biên (200.000đ, trần 50.000đ).

<details>
<summary>Lời giải</summary>

- Code: [`Discounts.cs`](Discounts.cs)
- Test: [`DiscountTests.cs`](DiscountTests.cs)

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
