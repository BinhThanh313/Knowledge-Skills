"""Factory method có sẵn trong Python."""

import logging
from collections import deque
from collections.abc import Iterable


def total(numbers: Iterable[int]) -> int:
    """Client chỉ biết Iterable: mỗi collection tự tạo iterator phù hợp qua __iter__."""
    result = 0
    iterator = iter(numbers)
    while (number := next(iterator, None)) is not None:
        result += number
    return result


def test_iter_different_collections_work_with_same_client():
    assert total([1, 2, 3]) == 6
    assert total(deque([1, 2, 3])) == 6
    assert type(iter([])) is not type(iter(deque()))


class RequestRecord(logging.LogRecord):
    def __init__(self, *args) -> None:
        super().__init__(*args)
        self.request_id = "abc"


class RequestLogger(logging.Logger):
    """Logger.info giữ nguyên, lớp con chỉ quyết định tạo loại LogRecord nào."""

    def makeRecord(
        self, name, level, fn, lno, msg, args, exc_info, func=None, extra=None, sinfo=None
    ):
        return RequestRecord(name, level, fn, lno, msg, args, exc_info, func, sinfo)


def logged_text(logger: logging.Logger, log_format: str) -> list[str]:
    """Client chỉ biết Logger, không biết LogRecord cụ thể."""
    lines = []
    handler = logging.Handler()
    handler.emit = lambda record: lines.append(handler.format(record))
    handler.setFormatter(logging.Formatter(log_format))
    logger.addHandler(handler)
    logger.info("Đặt hàng")
    return lines


def test_make_record_different_loggers_work_with_same_client():
    assert logged_text(logging.Logger("shop"), "%(message)s") == ["Đặt hàng"]
    assert logged_text(RequestLogger("shop"), "[%(request_id)s] %(message)s") == ["[abc] Đặt hàng"]
