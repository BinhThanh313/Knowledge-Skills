import pytest

from design_patterns.adapter.example.sms import (
    NotificationService,
    SpeedSmsAdapter,
    SpeedSmsApi,
    SpeedSmsClient,
    SpeedSmsRequest,
    SpeedSmsResponse,
)


class FakeSpeedSmsClient(SpeedSmsApi):
    """Adaptee giả: ghi lại request và trả status định trước, không gửi SMS thật."""

    def __init__(self, status: str = "success") -> None:
        self._status = status
        self.last: SpeedSmsRequest | None = None

    def send_message(self, request: SpeedSmsRequest) -> SpeedSmsResponse:
        self.last = request
        return SpeedSmsResponse(self._status)


# Chiều đi: tham số của Target phải thành đúng request của Adaptee.
@pytest.mark.parametrize("phone", ["0901234567", "+84901234567", "84901234567"])
def test_send_any_phone_format_sends_international_phone_and_message(phone):
    # Arrange
    fake = FakeSpeedSmsClient()
    adapter = SpeedSmsAdapter(fake)

    # Act
    adapter.send(phone, "Hi")

    # Assert
    assert fake.last == SpeedSmsRequest("84901234567", "Hi")


# Chiều về: kết quả của Adaptee phải thành đúng kết quả của Target.
@pytest.mark.parametrize(("status", "expected"), [("success", True), ("error", False)])
def test_send_client_returns_status_returns_matching_bool(status, expected):
    assert SpeedSmsAdapter(FakeSpeedSmsClient(status)).send("0901234567", "Hi") is expected


# Ghép thật: client cũ dùng thư viện mới mà không phải sửa.
def test_send_otp_through_adapter_returns_true():
    service = NotificationService(SpeedSmsAdapter(SpeedSmsClient()))
    assert service.send_otp("0901234567", "123456")
