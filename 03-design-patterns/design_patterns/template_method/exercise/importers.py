import json
from abc import ABC, abstractmethod
from collections.abc import Callable, Sequence
from dataclasses import dataclass
from decimal import Decimal
from typing import Any, TypeGuard, final


@dataclass(frozen=True)
class ImportResult:
    read: int
    valid: int
    failed: int


class RecordStore[T](ABC):
    @abstractmethod
    def save_all(self, records: Sequence[T]) -> None: ...


class DataImporter[T](ABC):
    @final
    def import_data(self, source: str) -> ImportResult:
        """Template method: _read → _parse → _validate → _save → _on_completed."""
        raw_records = self._read(source)
        records = [self._parse(raw_record) for raw_record in raw_records]
        valid_records = [record for record in records if self._validate(record)]

        if valid_records:
            self._save(valid_records)

        result = ImportResult(
            read=len(raw_records),
            valid=len(valid_records),
            failed=len(raw_records) - len(valid_records),
        )
        self._on_completed(result)
        return result

    @abstractmethod
    def _read(self, source: str) -> Sequence[Any]: ...

    @abstractmethod
    def _parse(self, raw_record: Any) -> T | None:
        """Trả None khi bản ghi không đọc được; _validate sẽ loại nó."""

    def _validate(self, record: T | None) -> TypeGuard[T]:
        return record is not None

    @abstractmethod
    def _save(self, records: Sequence[T]) -> None: ...

    def _on_completed(self, result: ImportResult) -> None:
        """Hook: mặc định không làm gì."""


@dataclass(frozen=True)
class Customer:
    name: str
    email: str


class CsvCustomerImporter(DataImporter[Customer]):
    """Đọc CSV đơn giản "name,email" có dòng tiêu đề, không hỗ trợ dấu phẩy trong ngoặc kép.

    read_text đọc nội dung từ source, dự án thật thường mở file.
    """

    _HEADER_LINES = 1

    def __init__(self, read_text: Callable[[str], str], store: RecordStore[Customer]) -> None:
        self._read_text = read_text
        self._store = store

    def _read(self, source: str) -> list[str]:
        lines = [line.strip() for line in self._read_text(source).split("\n")]
        return [line for line in lines if line][self._HEADER_LINES :]

    def _parse(self, raw_record: str) -> Customer | None:
        match [field.strip() for field in raw_record.split(",")]:
            case [name, email]:
                return Customer(name, email)
            case _:
                return None

    def _validate(self, record: Customer | None) -> TypeGuard[Customer]:
        return super()._validate(record) and record.name != "" and "@" in record.email

    def _save(self, records: Sequence[Customer]) -> None:
        self._store.save_all(records)


@dataclass(frozen=True)
class Product:
    name: str
    price: Decimal


class JsonProductImporter(DataImporter[Product]):
    """Đọc một mảng JSON các sản phẩm. read_text đọc nội dung từ source, dự án thật thường mở file."""

    def __init__(self, read_text: Callable[[str], str], store: RecordStore[Product]) -> None:
        self._read_text = read_text
        self._store = store

    def _read(self, source: str) -> list[Any]:
        return json.loads(self._read_text(source), parse_float=Decimal)

    def _parse(self, raw_record: Any) -> Product | None:
        # Một bản ghi sai kiểu được tính là lỗi, không làm hỏng cả lần import.
        match raw_record:
            case {"price": bool()}:  # bool là lớp con của int nên phải loại trước
                return None
            case {"name": str(name), "price": (int() | Decimal()) as price}:
                return Product(name, Decimal(price))
            case _:
                return None

    def _validate(self, record: Product | None) -> TypeGuard[Product]:
        return super()._validate(record) and record.name.strip() != "" and record.price > 0

    def _save(self, records: Sequence[Product]) -> None:
        self._store.save_all(records)
