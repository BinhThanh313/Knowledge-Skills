import io

import pytest

from design_patterns.factory_method.example.notifications import (
    EmailNotificationService,
    EmailSender,
    NotificationSender,
    NotificationService,
    SmsNotificationService,
    SmsSender,
    create_sender,
)


class SpySender(NotificationSender):
    def __init__(self) -> None:
        self.sent: list[str] = []

    def send(self, message: str) -> None:
        self.sent.append(message)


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


def test_notify_email_service_uses_email_sender():
    output = io.StringIO()
    EmailNotificationService(output).notify("Hi")
    assert output.getvalue() == "Email: Hi"


def test_notify_sms_service_uses_sms_sender():
    output = io.StringIO()
    SmsNotificationService(output).notify("Hi")
    assert output.getvalue() == "SMS: Hi"


@pytest.mark.parametrize(("channel", "expected"), [("email", EmailSender), ("sms", SmsSender)])
def test_create_sender_known_channel_returns_matching_sender(channel, expected):
    assert type(create_sender(channel, io.StringIO())) is expected


def test_create_sender_unknown_channel_raises():
    with pytest.raises(ValueError):
        create_sender("fax", io.StringIO())
