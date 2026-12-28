# Factory Method: ví dụ thực tế

## Vấn đề

Gọi thẳng class cụ thể rải khắp nơi khiến client phụ thuộc trực tiếp vào mọi triển khai (vi phạm DIP), thêm loại mới phải sửa nhiều chỗ. Ví dụ đời thực: gọi phở bò ở nhà hàng, bếp quyết định cách nấu.

```python
if channel == "email":
    EmailSender().send(message)
elif channel == "sms":
    SmsSender().send(message)
```

![Khách gọi món, bếp quyết định cách nấu và NotificationService gọi _create_sender](factory-method.svg)

| Vai trò | Đời thực | Trong code |
| --- | --- | --- |
| Product | Món ăn | `NotificationSender` |
| Creator | Nhà hàng | `NotificationService` |
| Factory Method | "Nấu món" | `_create_sender()` |
| Concrete Creator | Bếp phở, bếp nướng | `EmailNotificationService`, `SmsNotificationService` |

## Sơ đồ

```mermaid
classDiagram
    class NotificationSender {
        <<interface>>
        +send(str message)
    }
    class NotificationService {
        <<abstract>>
        #_create_sender()* NotificationSender
        +notify(str message)
    }
    NotificationSender <|.. EmailSender
    NotificationSender <|.. SmsSender
    NotificationService <|-- EmailNotificationService
    NotificationService <|-- SmsNotificationService
    NotificationService ..> NotificationSender : tạo
```

## Code

```python
class NotificationService(ABC):
    """Creator: biết khi nào cần sender, không biết sender cụ thể là gì."""

    def notify(self, message: str) -> None:
        self._create_sender().send(message)

    @abstractmethod
    def _create_sender(self) -> NotificationSender:
        """Factory method: lớp con quyết định tạo class nào."""


class EmailNotificationService(NotificationService):
    def __init__(self, output: TextIO) -> None:
        self._output = output

    def _create_sender(self) -> NotificationSender:
        return EmailSender(self._output)


def create_sender(channel: str, output: TextIO) -> NotificationSender:
    """Simple Factory (không thuộc GoF): một hàm chọn class theo tham số."""
    match channel:
        case "email":
            return EmailSender(output)
        case "sms":
            return SmsSender(output)
        case _:
            raise ValueError(f"Kênh '{channel}' không được hỗ trợ.")
```

Dễ nhầm: Simple Factory là một hàm `match` (hoặc `if`) tạo object; Factory Method (GoF) dùng kế thừa; Abstract Factory tạo một họ object liên quan (vd. `Button` + `Checkbox` cùng theme).

Code chạy được: [`notifications.py`](notifications.py)

## Unit test

Factory method cũng là chỗ để test chen object giả vào: lớp con dùng cho test trả về spy. Đặt tên là `Fake...` thay vì `Test...` để pytest không nhầm nó là class chứa test.

```python
class FakeNotificationService(NotificationService):
    """Override factory method để đưa sender giả vào."""

    def __init__(self, sender: NotificationSender) -> None:
        self._sender = sender

    def _create_sender(self) -> NotificationSender:
        return self._sender


def test_notify_any_sender_sends_message_through_created_sender():
    spy = SpySender()
    FakeNotificationService(spy).notify("Xin chào")
    assert spy.sent == ["Xin chào"]


@pytest.mark.parametrize(("channel", "expected"), [("email", EmailSender), ("sms", SmsSender)])
def test_create_sender_known_channel_returns_matching_sender(channel, expected):
    assert type(create_sender(channel, io.StringIO())) is expected
```

Test đầy đủ: [`test_notifications.py`](../../../tests/factory_method/test_notifications.py). Chạy riêng phần này (từ thư mục `03-design-patterns`):

```bash
python -m pytest tests/factory_method
```
