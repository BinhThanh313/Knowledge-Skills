"""Observer có sẵn trong Python."""

import asyncio
import logging


class ListHandler(logging.Handler):
    def __init__(self) -> None:
        super().__init__()
        self.messages: list[str] = []

    def emit(self, record: logging.LogRecord) -> None:
        self.messages.append(record.getMessage())


def test_logger_record_logged_notifies_handler_until_removed():
    cart = logging.Logger("cart")
    handler = ListHandler()

    cart.addHandler(handler)  # Subscribe
    cart.info("Thêm bút")
    cart.removeHandler(handler)  # Unsubscribe
    cart.info("Thêm vở")

    assert handler.messages == ["Thêm bút"]


def test_future_removed_callback_is_not_notified_when_done():
    notified = []

    def still_subscribed(future: asyncio.Future) -> None:
        notified.append("còn đăng ký")

    def unsubscribed(future: asyncio.Future) -> None:
        notified.append("đã hủy")

    async def scenario() -> None:
        future = asyncio.get_running_loop().create_future()
        future.add_done_callback(still_subscribed)
        future.add_done_callback(unsubscribed)
        future.remove_done_callback(unsubscribed)
        future.set_result(None)
        await asyncio.sleep(0)  # callback được gọi ở vòng lặp kế tiếp

    asyncio.run(scenario())

    assert notified == ["còn đăng ký"]
