# Strategy: ví dụ thực tế

## Vấn đề

Tính phí giao hàng bằng `if-else`: thêm cách giao mới phải sửa hàm cũ (vi phạm OCP) và khó test riêng từng cách. Ví dụ đời thực: Google Maps chọn ô tô, xe máy hay đi bộ cho cùng lộ trình.

```python
def calculate_fee(order: Order, method: str) -> Decimal:
    if method == "standard":
        return 15_000 + order.weight_kg * 5_000
    if method == "express":
        return 40_000 + order.weight_kg * 10_000
    raise ValueError(method)
```

![Bản đồ chọn phương tiện và Checkout chọn cách tính phí](strategy.svg)

| Vai trò | Đời thực | Trong code |
| --- | --- | --- |
| Context | Ứng dụng bản đồ | `Checkout` |
| Strategy | "Cách đi" | `ShippingStrategy` |
| Concrete Strategy | Ô tô, xe máy, đi bộ | `StandardShipping`, `ExpressShipping`, `FreeShipping` |

## Sơ đồ

```mermaid
classDiagram
    class ShippingStrategy {
        <<interface>>
        +calculate_fee(Order) Decimal
    }
    class Checkout {
        -ShippingStrategy shipping
        +total(Order) Decimal
    }
    ShippingStrategy <|.. StandardShipping
    ShippingStrategy <|.. ExpressShipping
    Checkout o--> ShippingStrategy
```

## Code

```python
class ShippingStrategy(ABC):
    @abstractmethod
    def calculate_fee(self, order: Order) -> Decimal: ...


class StandardShipping(ShippingStrategy):
    _BASE_FEE = Decimal(15_000)
    _FEE_PER_KG = Decimal(5_000)

    def calculate_fee(self, order: Order) -> Decimal:
        return self._BASE_FEE + order.weight_kg * self._FEE_PER_KG


class FreeShipping(ShippingStrategy):
    """Miễn phí cho đơn từ ngưỡng trở lên, dưới ngưỡng thì dùng strategy dự phòng."""

    def __init__(self, threshold: Decimal, fallback: ShippingStrategy) -> None:
        self._threshold = threshold
        self._fallback = fallback

    def calculate_fee(self, order: Order) -> Decimal:
        if order.subtotal >= self._threshold:
            return Decimal(0)
        return self._fallback.calculate_fee(order)


class Checkout:
    def __init__(self, shipping: ShippingStrategy) -> None:
        self._shipping = shipping

    def total(self, order: Order) -> Decimal:
        return order.subtotal + self._shipping.calculate_fee(order)
```

Code chạy được: [`shipping.py`](shipping.py)

## Unit test

Test hai phần tách rời: từng strategy với số thật, và `Checkout` với strategy giả để không phụ thuộc công thức phí.

```python
@pytest.mark.parametrize(("weight_kg", "expected"), [(0, 40_000), (2, 60_000)])
def test_calculate_fee_express_returns_base_plus_per_kg(weight_kg, expected):
    assert ExpressShipping().calculate_fee(order(weight_kg=weight_kg)) == expected


class FixedFee(ShippingStrategy):
    """Strategy giả: cô lập Checkout khỏi công thức tính phí thật."""

    def __init__(self, fee: int) -> None:
        self._fee = Decimal(fee)

    def calculate_fee(self, order: Order) -> Decimal:
        return self._fee


def test_total_any_strategy_adds_fee_to_subtotal():
    assert Checkout(FixedFee(10_000)).total(order(100_000)) == 110_000
```

Test đầy đủ: [`test_shipping.py`](../../../tests/strategy/test_shipping.py). Chạy riêng phần này (từ thư mục `03-design-patterns`):

```bash
python -m pytest tests/strategy
```
