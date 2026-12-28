from abc import ABC, abstractmethod
from decimal import Decimal

from design_patterns.strategy.example.shipping import Order, ShippingStrategy


class DiscountStrategy(ABC):
    @abstractmethod
    def calculate_discount(self, subtotal: Decimal, shipping_fee: Decimal) -> Decimal: ...


class NoDiscount(DiscountStrategy):
    def calculate_discount(self, subtotal: Decimal, shipping_fee: Decimal) -> Decimal:
        return Decimal(0)


class TenPercentDiscount(DiscountStrategy):
    _RATE = Decimal("0.1")
    _MAX_DISCOUNT = Decimal(50_000)

    def calculate_discount(self, subtotal: Decimal, shipping_fee: Decimal) -> Decimal:
        return min(subtotal * self._RATE, self._MAX_DISCOUNT)


class FlatDiscount(DiscountStrategy):
    _AMOUNT = Decimal(20_000)
    _MIN_SUBTOTAL = Decimal(200_000)

    def calculate_discount(self, subtotal: Decimal, shipping_fee: Decimal) -> Decimal:
        return self._AMOUNT if subtotal >= self._MIN_SUBTOTAL else Decimal(0)


class FreeShippingDiscount(DiscountStrategy):
    def calculate_discount(self, subtotal: Decimal, shipping_fee: Decimal) -> Decimal:
        return shipping_fee


_DISCOUNTS: dict[str, DiscountStrategy] = {
    "PERCENT10": TenPercentDiscount(),
    "FLAT20K": FlatDiscount(),
    "FREESHIP": FreeShippingDiscount(),
}


def discount_from_code(code: str | None) -> DiscountStrategy:
    if code is None or not code.strip():
        return NoDiscount()

    discount = _DISCOUNTS.get(code.upper())
    if discount is None:
        raise ValueError(f"Mã giảm giá '{code}' không hợp lệ.")
    return discount


class DiscountedCheckout:
    """Kết hợp hai strategy độc lập: cách giao hàng và cách giảm giá."""

    def __init__(self, shipping: ShippingStrategy, discount: DiscountStrategy) -> None:
        self._shipping = shipping
        self._discount = discount

    def total(self, order: Order) -> Decimal:
        fee = self._shipping.calculate_fee(order)
        discount = self._discount.calculate_discount(order.subtotal, fee)
        return max(Decimal(0), order.subtotal + fee - discount)
