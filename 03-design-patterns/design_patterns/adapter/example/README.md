# Adapter: ví dụ thực tế

## Vấn đề

Hệ thống gọi `SmsSender` ở 50 chỗ, nhưng thư viện SMS mới (`SpeedSmsClient`) có API khác và không sửa được. Ví dụ đời thực: cục chuyển đổi ổ cắm khi đi nước ngoài.

![Cục chuyển đổi ổ cắm và SpeedSmsAdapter](adapter.svg)

| Vai trò | Đời thực | Trong code |
| --- | --- | --- |
| Client | Thiết bị có phích 2 chấu dẹt | `NotificationService` |
| Target | Kiểu ổ mà phích đó cắm vừa | `SmsSender` |
| Adapter | Cục chuyển đổi | `SpeedSmsAdapter` |
| Adaptee | Ổ cắm Anh 3 chấu | `SpeedSmsClient` |

```python
class SmsSender(ABC):  # hệ thống đang dùng
    @abstractmethod
    def send(self, phone: str, message: str) -> bool: ...


class SpeedSmsApi(ABC):  # thư viện mới
    @abstractmethod
    def send_message(self, request: SpeedSmsRequest) -> SpeedSmsResponse: ...
```

## Sơ đồ

```mermaid
classDiagram
    class SmsSender {
        <<interface>>
        +send(phone, message) bool
    }
    class SpeedSmsAdapter {
        -SpeedSmsApi client
        +send(phone, message) bool
    }
    class SpeedSmsApi {
        <<interface>>
        +send_message(SpeedSmsRequest) SpeedSmsResponse
    }
    NotificationService --> SmsSender
    SmsSender <|.. SpeedSmsAdapter
    SpeedSmsAdapter --> SpeedSmsApi
    SpeedSmsApi <|.. SpeedSmsClient
```

## Code

```python
class SpeedSmsAdapter(SmsSender):
    """Adapter: đổi lời gọi SmsSender thành lời gọi SpeedSmsApi."""

    _SUCCESS_STATUS = "success"
    _VIETNAM_COUNTRY_CODE = "84"

    def __init__(self, client: SpeedSmsApi) -> None:
        self._client = client

    def send(self, phone: str, message: str) -> bool:
        request = SpeedSmsRequest(self._to_international(phone), message)
        return self._client.send_message(request).status == self._SUCCESS_STATUS

    @classmethod
    def _to_international(cls, phone: str) -> str:
        """Đổi "0901234567" và "+84901234567" thành "84901234567"."""
        if phone.startswith("0"):
            return cls._VIETNAM_COUNTRY_CODE + phone[1:]
        return phone.removeprefix("+")
```

Code chạy được: [`sms.py`](sms.py)

Ưu tiên Object Adapter (dùng composition) hơn Class Adapter (kế thừa cả Target lẫn Adaptee). Python cho đa kế thừa nên viết được Class Adapter, nhưng khi đó adapter dính chặt vào một Adaptee và lộ luôn các hàm của nó.

## Unit test

Adapter chỉ làm việc chuyển đổi, nên test đúng hai chiều chuyển đổi, với Adaptee giả để không gửi SMS thật:

1. **Chiều đi**: tham số của Target thành đúng request của Adaptee (fake ghi lại request cuối).
2. **Chiều về**: kết quả của Adaptee thành đúng kết quả của Target (fake trả status định trước).

```python
class FakeSpeedSmsClient(SpeedSmsApi):
    """Adaptee giả: ghi lại request và trả status định trước, không gửi SMS thật."""

    def __init__(self, status: str = "success") -> None:
        self._status = status
        self.last: SpeedSmsRequest | None = None

    def send_message(self, request: SpeedSmsRequest) -> SpeedSmsResponse:
        self.last = request
        return SpeedSmsResponse(self._status)


@pytest.mark.parametrize("phone", ["0901234567", "+84901234567", "84901234567"])
def test_send_any_phone_format_sends_international_phone_and_message(phone):
    # Arrange
    fake = FakeSpeedSmsClient()
    adapter = SpeedSmsAdapter(fake)

    # Act
    adapter.send(phone, "Hi")

    # Assert
    assert fake.last == SpeedSmsRequest("84901234567", "Hi")


@pytest.mark.parametrize(("status", "expected"), [("success", True), ("error", False)])
def test_send_client_returns_status_returns_matching_bool(status, expected):
    assert SpeedSmsAdapter(FakeSpeedSmsClient(status)).send("0901234567", "Hi") is expected
```

Test đầy đủ: [`test_sms.py`](../../../tests/adapter/test_sms.py). Chạy riêng phần Adapter (từ thư mục `03-design-patterns`):

```bash
python -m pytest tests/adapter
```
