"""Facade có sẵn trong Python: so một lời gọi với các bước nó che đi."""

import io
import json
from pathlib import Path


def read_manually(path: Path) -> str:
    with io.FileIO(path) as raw, io.BufferedReader(raw) as buffered:
        with io.TextIOWrapper(buffered, encoding="utf-8") as reader:
            return reader.read()


def test_read_text_one_call_equals_manual_streams(tmp_path):
    path = tmp_path / "chao.txt"
    path.write_text("Xin chào", encoding="utf-8")
    assert path.read_text(encoding="utf-8") == read_manually(path) == "Xin chào"


def write_json_manually(value: object) -> str:
    buffer = io.StringIO()
    for chunk in json.JSONEncoder().iterencode(value):
        buffer.write(chunk)
    return buffer.getvalue()


def test_dumps_one_call_equals_manual_encoder():
    person = {"name": "An", "age": 20}
    assert json.dumps(person) == write_json_manually(person) == '{"name": "An", "age": 20}'
