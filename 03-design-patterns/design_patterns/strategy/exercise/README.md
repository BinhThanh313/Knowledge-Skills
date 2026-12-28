# Strategy: bài tập nâng cao

Thêm mã giảm giá cho `Checkout`: `PERCENT10` (giảm 10% subtotal, tối đa 50.000đ), `FLAT20K` (giảm 20.000đ cho đơn từ 200.000đ), `FREESHIP` (miễn phí ship), không mã (không giảm).
- Tạo `DiscountStrategy` với mỗi mã một class; `Checkout` nhận cả `ShippingStrategy` và `DiscountStrategy`.
- Tạo hàm `discount_from_code(code: str | None)`; mã sai ném `ValueError`.
- Tổng tiền không bao giờ âm.
- Viết unit test cho từng strategy, factory và các biên (200.000đ, trần 50.000đ).

<details>
<summary>Lời giải</summary>

- Code: [`discounts.py`](discounts.py)
- Test: [`test_discounts.py`](../../../tests/strategy/test_discounts.py)

```python
class DiscountedCheckout:
    """Kết hợp hai strategy độc lập: cách giao hàng và cách giảm giá."""

    def __init__(self, shipping: ShippingStrategy, discount: DiscountStrategy) -> None:
        self._shipping = shipping
        self._discount = discount

    def total(self, order: Order) -> Decimal:
        fee = self._shipping.calculate_fee(order)
        discount = self._discount.calculate_discount(order.subtotal, fee)
        return max(Decimal(0), order.subtotal + fee - discount)
```

Điểm cần chú ý:
- Lời giải dùng class mới `DiscountedCheckout` để giữ nguyên `Checkout` của phần mẫu.
- `DiscountStrategy` nhận cả phí ship, nhờ vậy `FREESHIP` cũng chỉ là một strategy, không cần `if` riêng.
- Factory dùng dictionary: thêm mã mới là thêm một dòng.

</details>
