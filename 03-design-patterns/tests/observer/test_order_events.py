from design_patterns.observer.example.order_events import EmailNotifier, InventoryUpdater, Order, OrderObserver, OrderService

ORDER = Order(id=1, product="Bút", quantity=2)


class SpyObserver(OrderObserver):
    """Spy: chỉ ghi lại những gì nhận được."""

    def __init__(self) -> None:
        self.received: list[Order] = []

    def on_order_placed(self, order: Order) -> None:
        self.received.append(order)


class OneTimeObserver(OrderObserver):
    def __init__(self, service: OrderService) -> None:
        self._service = service

    def on_order_placed(self, order: Order) -> None:
        self._service.unsubscribe(self)


def test_place_order_two_subscribers_notifies_both():
    service = OrderService()
    first, second = SpyObserver(), SpyObserver()
    service.subscribe(first)
    service.subscribe(second)

    service.place_order(ORDER)

    assert first.received == [ORDER]
    assert second.received == [ORDER]


def test_place_order_after_unsubscribe_does_not_notify():
    service = OrderService()
    spy = SpyObserver()
    service.subscribe(spy)
    service.unsubscribe(spy)

    service.place_order(ORDER)

    assert spy.received == []


def test_place_order_observer_unsubscribes_itself_still_notifies_next():
    service = OrderService()
    spy = SpyObserver()
    service.subscribe(OneTimeObserver(service))
    service.subscribe(spy)

    service.place_order(ORDER)

    assert spy.received == [ORDER]


def test_on_order_placed_email_notifier_sends_order_id():
    sent = []
    EmailNotifier(sent.append).on_order_placed(ORDER)
    assert sent == ["Đã nhận đơn hàng #1"]


def test_on_order_placed_inventory_updater_reduces_stock():
    stock = {"Bút": 10}
    InventoryUpdater(stock).on_order_placed(ORDER)
    assert stock["Bút"] == 8
