from abc import ABC, abstractmethod
from dataclasses import dataclass


class SmsSender(ABC):
    """Target: interface mà hệ thống đang dùng ở khắp nơi."""

    @abstractmethod
    def send(self, phone: str, message: str) -> bool: ...


class NotificationService:
    """Client: chỉ biết SmsSender, không biết nhà cung cấp nào đứng sau."""

    def __init__(self, sms: SmsSender) -> None:
        self._sms = sms

    def send_otp(self, phone: str, otp: str) -> bool:
        return self._sms.send(phone, f"Ma OTP cua ban la {otp}")


# ----- Thư viện bên thứ ba (giả lập): coi như không sửa được -----


@dataclass(frozen=True)
class SpeedSmsRequest:
    to: str
    content: str


@dataclass(frozen=True)
class SpeedSmsResponse:
    status: str


class SpeedSmsApi(ABC):
    @abstractmethod
    def send_message(self, request: SpeedSmsRequest) -> SpeedSmsResponse: ...


class SpeedSmsClient(SpeedSmsApi):
    """Adaptee: chỉ nhận số dạng 84xxxxxxxxx, trả kết quả bằng chuỗi."""

    def send_message(self, request: SpeedSmsRequest) -> SpeedSmsResponse:
        return SpeedSmsResponse("success" if request.to.startswith("84") else "error")


# ----- Adapter -----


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
