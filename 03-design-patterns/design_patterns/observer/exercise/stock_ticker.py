from abc import ABC, abstractmethod
from collections.abc import Callable
from dataclasses import dataclass
from decimal import Decimal
from typing import Self


@dataclass(frozen=True)
class PriceChange:
    symbol: str
    old_price: Decimal | None  # None khi mã có giá lần đầu
    new_price: Decimal


class PriceObserver(ABC):
    @abstractmethod
    def on_price_changed(self, change: PriceChange) -> None: ...


class Subscription:
    """Một lần đăng ký. Gọi close() để hủy, hoặc dùng với câu lệnh with."""

    def __init__(self, symbol: str, observer: PriceObserver, owner: "list[Subscription]") -> None:
        self.symbol = symbol
        self.observer = observer
        self._owner = owner

    def close(self) -> None:
        if self in self._owner:
            self._owner.remove(self)

    def __enter__(self) -> Self:
        return self

    def __exit__(self, *exc_info: object) -> None:
        self.close()


class StockTicker:
    """Subject giữ giá nhiều mã. Không dùng đồng thời từ nhiều thread.

    on_observer_failed nhận lỗi do observer ném ra (thường để ghi log).
    """

    def __init__(self, on_observer_failed: Callable[[Exception], object]) -> None:
        self._on_observer_failed = on_observer_failed
        self._prices: dict[str, Decimal] = {}
        self._subscriptions: list[Subscription] = []

    def subscribe(self, symbol: str, observer: PriceObserver) -> Subscription:
        subscription = Subscription(symbol, observer, self._subscriptions)
        self._subscriptions.append(subscription)
        return subscription

    def update_price(self, symbol: str, price: Decimal) -> None:
        if price <= 0:
            raise ValueError("Giá phải lớn hơn 0.")

        old_price = self._prices.get(symbol)
        if old_price == price:
            return

        self._prices[symbol] = price
        self._notify(PriceChange(symbol, old_price, price))

    def _notify(self, change: PriceChange) -> None:
        # Danh sách mới, nên observer hủy đăng ký ngay khi đang được báo cũng không sao.
        for subscription in [s for s in self._subscriptions if s.symbol == change.symbol]:
            try:
                subscription.observer.on_price_changed(change)
            except Exception as error:
                # Bắt mọi lỗi: observer là code bên ngoài, một cái hỏng không được chặn cái khác.
                self._on_observer_failed(error)


class PriceAlert(PriceObserver):
    """Báo khi giá đi từ dưới (hoặc bằng) ngưỡng lên trên ngưỡng, không báo lặp khi giá vẫn ở trên."""

    def __init__(self, threshold: Decimal, alert: Callable[[PriceChange], object]) -> None:
        self._threshold = threshold
        self._alert = alert

    def on_price_changed(self, change: PriceChange) -> None:
        was_above = change.old_price is not None and change.old_price > self._threshold
        if not was_above and change.new_price > self._threshold:
            self._alert(change)


class PriceLogger(PriceObserver):
    def __init__(self) -> None:
        self._changes: list[PriceChange] = []

    @property
    def changes(self) -> tuple[PriceChange, ...]:
        return tuple(self._changes)

    def on_price_changed(self, change: PriceChange) -> None:
        self._changes.append(change)
