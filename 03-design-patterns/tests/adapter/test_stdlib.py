"""Các adapter có sẵn trong Python và một adapter tự viết cho kiểu của thư viện chuẩn."""

import io
from contextlib import redirect_stdout
from functools import cmp_to_key
from typing import TextIO

from design_patterns.adapter.stdlib.line_callback_writer import LineCallbackWriter


def count_lines(reader: TextIO) -> int:
    """Client chỉ biết file dạng chữ, không biết byte hay encoding."""
    return sum(1 for _ in reader)


def test_text_io_wrapper_byte_stream_reads_as_text():
    raw = io.BytesIO("Hà Nội\nĐà Nẵng".encode())
    assert count_lines(io.TextIOWrapper(raw, encoding="utf-8")) == 2


def test_cmp_to_key_compare_function_sorts_as_key():
    # sorted cần key, ta chỉ có một hàm so sánh hai phần tử.
    def by_length(a: str, b: str) -> int:
        return len(a) - len(b)

    assert sorted(["ccc", "a", "bb"], key=cmp_to_key(by_length)) == ["a", "bb", "ccc"]


def test_line_callback_writer_print_calls_back_per_line():
    lines = []
    with LineCallbackWriter(lines.append) as writer, redirect_stdout(writer):
        print("Xin chào")
        print("a", end="")
        print(1, end="")
    assert lines == ["Xin chào", "a1"]
