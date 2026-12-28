from abc import ABC, abstractmethod
from typing import TextIO


class NotificationSender(ABC):
    @abstractmethod
    def send(self, message: str) -> None: ...


class EmailSender(NotificationSender):
    def __init__(self, output: TextIO) -> None:
        self._output = output

    def send(self, message: str) -> None:
        self._output.write(f"Email: {message}")


class SmsSender(NotificationSender):
    def __init__(self, output: TextIO) -> None:
        self._output = output

    def send(self, message: str) -> None:
        self._output.write(f"SMS: {message}")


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


class SmsNotificationService(NotificationService):
    def __init__(self, output: TextIO) -> None:
        self._output = output

    def _create_sender(self) -> NotificationSender:
        return SmsSender(self._output)


def create_sender(channel: str, output: TextIO) -> NotificationSender:
    """Simple Factory (không thuộc GoF): một hàm chọn class theo tham số."""
    match channel:
        case "email":
            return EmailSender(output)
        case "sms":
            return SmsSender(output)
        case _:
            raise ValueError(f"Kênh '{channel}' không được hỗ trợ.")
