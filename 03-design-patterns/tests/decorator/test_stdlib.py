"""Decorator có sẵn trong Python: GzipFile và BufferedWriter đều là file và đều bọc một file."""

import gzip
import io
from functools import cache
from typing import BinaryIO

TEXT = "a" * 10_000


def write_text(stream: BinaryIO) -> None:
    """Client chỉ biết file nhị phân, không biết bên trong có bao nhiêu lớp."""
    stream.write(TEXT.encode())


def test_gzip_file_wraps_stream_compresses_transparently():
    plain = io.BytesIO()
    compressed = io.BytesIO()

    write_text(plain)
    with io.BufferedWriter(gzip.GzipFile(fileobj=compressed, mode="wb")) as stream:
        write_text(stream)

    assert len(compressed.getvalue()) < len(plain.getvalue())


def test_gzip_file_wraps_compressed_stream_restores_text():
    compressed = io.BytesIO()
    with gzip.GzipFile(fileobj=compressed, mode="wb") as stream:
        write_text(stream)

    compressed.seek(0)
    with io.TextIOWrapper(gzip.GzipFile(fileobj=compressed), encoding="utf-8") as reader:
        assert reader.read() == TEXT


def test_cache_wraps_function_calls_inner_once():
    calls = []

    @cache
    def square(number: int) -> int:
        calls.append(number)
        return number * number

    assert (square(3), square(3)) == (9, 9)
    assert calls == [3]
