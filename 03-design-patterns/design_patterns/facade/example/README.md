# Facade: ví dụ thực tế

## Vấn đề

Controller gọi thẳng 5 service (kho, giá, thanh toán, vận đơn, email), dễ phụ thuộc chặt và phải chép lại cùng chuỗi gọi ở mobile hoặc job nền. Ví dụ đời thực: nút "Xem phim" trên remote bật TV, HDMI, loa và tắt đèn.

```python
if not inventory.is_available(cart.items):
    return bad_request()
total = pricing.calculate(cart.items, cart.coupon)
if not payment.charge(cart.customer_id, total).success:
    return bad_request()
inventory.reserve(cart.items)
shipment = shipping.create_shipment(cart.address)
email.send_confirmation(cart.customer_id, shipment.tracking_code)
```

![Nút Xem phim trên remote và OrderFacade gọi năm service](facade.svg)

| Vai trò | Đời thực | Trong code |
| --- | --- | --- |
| Client | Người xem | `CheckoutController` |
| Facade | Nút "Xem phim" | `OrderFacade` |
| Hệ thống con | TV, HDMI, loa, đèn | `InventoryService`, `PricingService`... |

## Sơ đồ

```mermaid
classDiagram
    class OrderFacade {
        +place_order(Cart cart) OrderResult
    }
    CheckoutController --> OrderFacade
    OrderFacade --> InventoryService
    OrderFacade --> PricingService
    OrderFacade --> PaymentService
    OrderFacade --> ShippingService
    OrderFacade --> EmailService
```

## Code

```python
class OrderFacade:
    """Một cửa duy nhất để đặt hàng. Chỉ điều phối, không chứa logic của từng service."""

    def __init__(
        self,
        inventory: InventoryService,
        pricing: PricingService,
        payment: PaymentService,
        shipping: ShippingService,
        email: EmailService,
    ) -> None:
        self._inventory = inventory
        self._pricing = pricing
        self._payment = payment
        self._shipping = shipping
        self._email = email

    def place_order(self, cart: Cart) -> OrderResult:
        if not self._inventory.is_available(cart.items):
            return OrderResult.fail("Hết hàng")

        total = self._pricing.calculate(cart.items, cart.coupon)
        if not self._payment.charge(cart.customer_id, total).success:
            return OrderResult.fail("Thanh toán lỗi")

        self._inventory.reserve(cart.items)
        shipment = self._shipping.create_shipment(cart.address)
        self._email.send_confirmation(cart.customer_id, shipment.tracking_code)
        return OrderResult.ok(shipment.tracking_code)
```

`__init__` có 5 tham số, nhiều hơn mức nên dùng cho hàm thường. Facade chấp nhận được vì việc của nó là gom hệ thống con; nếu số này còn tăng thì nên tách thành nhiều facade.

Code chạy được: [`order_facade.py`](order_facade.py)

## Unit test

Dùng một fake đóng vai cả hệ thống con để ghi lại thứ tự gọi. Test chính là các nhánh dừng sớm: bước nào không được chạy.

```python
def test_place_order_all_services_succeed_calls_them_in_order():
    shop = FakeShop()

    result = shop.create_facade().place_order(CART)

    assert result == OrderResult.ok("VN123")
    assert shop.calls == [
        "is_available",
        "calculate",
        "charge 7 10000",
        "reserve",
        "create_shipment Hà Nội",
        "send_confirmation 7 VN123",
    ]


def test_place_order_out_of_stock_does_not_charge():
    shop = FakeShop(in_stock=False)
    assert not shop.create_facade().place_order(CART).success
    assert shop.calls == ["is_available"]
```

Test đầy đủ: [`test_order_facade.py`](../../../tests/facade/test_order_facade.py). Chạy riêng phần này (từ thư mục `03-design-patterns`):

```bash
python -m pytest tests/facade
```
