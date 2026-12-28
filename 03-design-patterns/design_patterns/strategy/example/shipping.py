from abc import ABC, abstractmethod
from dataclasses import dataclass
from decimal import Decimal


@dataclass(frozen=True)
class Order:
    subtotal: Decimal
    weight_kg: Decimal


class ShippingStrategy(ABC):
    @abstractmethod
    def calculate_fee(self, order: Order) -> Decimal: ...


class StandardShipping(ShippingStrategy):
    _BASE_FEE = Decimal(15_000)
    _FEE_PER_KG = Decimal(5_000)

    def calculate_fee(self, order: Order) -> Decimal:
        return self._BASE_FEE + order.weight_kg * self._FEE_PER_KG


class ExpressShipping(ShippingStrategy):
    _BASE_FEE = Decimal(40_000)
    _FEE_PER_KG = Decimal(10_000)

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
