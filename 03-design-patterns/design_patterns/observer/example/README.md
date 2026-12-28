# Observer: ví dụ thực tế

## Vấn đề

`place_order` gọi thẳng email, kho, loyalty khiến `OrderService` phụ thuộc chặt vào mọi bên liên quan và vi phạm OCP mỗi khi thêm tác vụ mới. Ví dụ đời thực: đăng ký kênh YouTube để nhận thông báo video mới.

```python
def place_order(self, order: Order) -> None:
    self._save(order)
    self._email.send(order)
    self._inventory.reduce(order)
    self._loyalty.add_points(order)
```

![Kênh YouTube báo video mới và OrderService báo đơn mới](observer.svg)

| Vai trò | Đời thực | Trong code |
| --- | --- | --- |
| Subject | Kênh YouTube | `OrderService` |
| Observer | "Người đăng ký" | `OrderObserver` |
| Concrete Observer | An, Bình | `EmailNotifier`, `InventoryUpdater` |

## Sơ đồ

```mermaid
classDiagram
    class OrderObserver {
        <<interface>>
        +on_order_placed(Order)
    }
    class OrderService {
        -list~OrderObserver~ observers
        +subscribe(OrderObserver)
        +unsubscribe(OrderObserver)
        +place_order(Order)
    }
    OrderObserver <|.. EmailNotifier
    OrderObserver <|.. InventoryUpdater
    OrderService o--> OrderObserver
```

## Code

```python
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
```

Code chạy được: [`order_events.py`](order_events.py)

## Unit test

Dùng spy observer chỉ ghi lại những gì nhận được, rồi kiểm tra ai được báo và ai không.

```python
class SpyObserver(OrderObserver):
    """Spy: chỉ ghi lại những gì nhận được."""

    def __init__(self) -> None:
        self.received: list[Order] = []

    def on_order_placed(self, order: Order) -> None:
        self.received.append(order)


def test_place_order_after_unsubscribe_does_not_notify():
    service = OrderService()
    spy = SpyObserver()
    service.subscribe(spy)
    service.unsubscribe(spy)

    service.place_order(ORDER)

    assert spy.received == []
```

Test đầy đủ: [`test_order_events.py`](../../../tests/observer/test_order_events.py). Chạy riêng phần này (từ thư mục `03-design-patterns`):

```bash
python -m pytest tests/observer
```
