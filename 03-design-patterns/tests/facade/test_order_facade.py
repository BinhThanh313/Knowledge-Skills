from decimal import Decimal

from design_patterns.facade.example.order_facade import (
    Cart,
    EmailService,
    InventoryService,
    Item,
    OrderFacade,
    OrderResult,
    PaymentResult,
    PaymentService,
    PricingService,
    Shipment,
    ShippingService,
)

CART = Cart(customer_id=7, items=[Item("Bút", 2)], address="Hà Nội")


class FakeShop(InventoryService, PricingService, PaymentService, ShippingService, EmailService):
    """Giả cả hệ thống con trong một class để ghi được thứ tự gọi giữa các service."""

    def __init__(self, *, in_stock: bool = True, payment_succeeds: bool = True) -> None:
        self._in_stock = in_stock
        self._payment_succeeds = payment_succeeds
        self.calls: list[str] = []

    def create_facade(self) -> OrderFacade:
        return OrderFacade(self, self, self, self, self)

    def is_available(self, items):
        self.calls.append("is_available")
        return self._in_stock

    def calculate(self, items, coupon):
        self.calls.append("calculate")
        return Decimal(10_000)

    def charge(self, customer_id, amount):
        self.calls.append(f"charge {customer_id} {amount}")
        return PaymentResult(self._payment_succeeds)

    def reserve(self, items):
        self.calls.append("reserve")

    def create_shipment(self, address):
        self.calls.append(f"create_shipment {address}")
        return Shipment("VN123")

    def send_confirmation(self, customer_id, tracking_code):
        self.calls.append(f"send_confirmation {customer_id} {tracking_code}")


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


def test_place_order_payment_fails_does_not_reserve_or_ship():
    shop = FakeShop(payment_succeeds=False)
    assert not shop.create_facade().place_order(CART).success
    assert shop.calls == ["is_available", "calculate", "charge 7 10000"]
