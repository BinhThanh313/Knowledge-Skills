from abc import ABC, abstractmethod
from collections.abc import Sequence
from dataclasses import dataclass
from decimal import Decimal


@dataclass(frozen=True)
class Item:
    product: str
    quantity: int


@dataclass(frozen=True)
class Cart:
    customer_id: int
    items: Sequence[Item]
    address: str
    coupon: str | None = None


@dataclass(frozen=True)
class PaymentResult:
    success: bool


@dataclass(frozen=True)
class Shipment:
    tracking_code: str


@dataclass(frozen=True)
class OrderResult:
    success: bool
    message: str

    @classmethod
    def ok(cls, tracking_code: str) -> "OrderResult":
        return cls(True, tracking_code)

    @classmethod
    def fail(cls, reason: str) -> "OrderResult":
        return cls(False, reason)


# ----- Hệ thống con: mỗi service một việc -----


class InventoryService(ABC):
    @abstractmethod
    def is_available(self, items: Sequence[Item]) -> bool: ...

    @abstractmethod
    def reserve(self, items: Sequence[Item]) -> None: ...


class PricingService(ABC):
    @abstractmethod
    def calculate(self, items: Sequence[Item], coupon: str | None) -> Decimal: ...


class PaymentService(ABC):
    @abstractmethod
    def charge(self, customer_id: int, amount: Decimal) -> PaymentResult: ...


class ShippingService(ABC):
    @abstractmethod
    def create_shipment(self, address: str) -> Shipment: ...


class EmailService(ABC):
    @abstractmethod
    def send_confirmation(self, customer_id: int, tracking_code: str) -> None: ...


# ----- Facade -----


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
