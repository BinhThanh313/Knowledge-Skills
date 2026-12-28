from abc import ABC, abstractmethod
from collections.abc import Callable, MutableMapping
from dataclasses import dataclass


@dataclass(frozen=True)
class Order:
    id: int
    product: str
    quantity: int


class OrderObserver(ABC):
    @abstractmethod
    def on_order_placed(self, order: Order) -> None: ...


class OrderService:
    """Subject: chỉ biết OrderObserver, không biết ai đang lắng nghe."""

    def __init__(self) -> None:
        self._observers: list[OrderObserver] = []

    def subscribe(self, observer: OrderObserver) -> None:
        self._observers.append(observer)

    def unsubscribe(self, observer: OrderObserver) -> None:
        if observer in self._observers:
            self._observers.remove(observer)

    def place_order(self, order: Order) -> None:
        # Duyệt trên bản sao vì observer có thể hủy đăng ký ngay khi đang được báo.
        for observer in list(self._observers):
            observer.on_order_placed(order)


class EmailNotifier(OrderObserver):
    def __init__(self, send_email: Callable[[str], object]) -> None:
        self._send_email = send_email

    def on_order_placed(self, order: Order) -> None:
        self._send_email(f"Đã nhận đơn hàng #{order.id}")


class InventoryUpdater(OrderObserver):
    def __init__(self, stock: MutableMapping[str, int]) -> None:
        self._stock = stock

    def on_order_placed(self, order: Order) -> None:
        self._stock[order.product] -= order.quantity
