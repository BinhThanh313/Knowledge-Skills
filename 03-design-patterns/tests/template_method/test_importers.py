from decimal import Decimal

import pytest

from design_patterns.template_method.exercise.importers import (
    CsvCustomerImporter,
    Customer,
    DataImporter,
    ImportResult,
    JsonProductImporter,
    Product,
    RecordStore,
)


class SpyImporter(DataImporter[str]):
    """Spy: ghi lại thứ tự các bước. Bản ghi "x" được coi là không đọc được."""

    def __init__(self) -> None:
        self.steps: list[str] = []

    def _read(self, source):
        self.steps.append("read")
        return [record for record in source.split(",") if record]

    def _parse(self, raw_record):
        self.steps.append("parse")
        return None if raw_record == "x" else raw_record

    def _validate(self, record):
        self.steps.append("validate")
        return super()._validate(record)

    def _save(self, records):
        self.steps.append(f"save {','.join(records)}")

    def _on_completed(self, result):
        self.steps.append("on_completed")


class TestDataImporter:
    def test_import_data_valid_record_runs_steps_in_order(self):
        importer = SpyImporter()
        importer.import_data("a")
        assert importer.steps == ["read", "parse", "validate", "save a", "on_completed"]

    def test_import_data_mixed_records_saves_only_valid_and_counts_all(self):
        importer = SpyImporter()
        result = importer.import_data("a,x,b")
        assert result == ImportResult(read=3, valid=2, failed=1)
        assert "save a,b" in importer.steps

    @pytest.mark.parametrize(
        ("source", "read"),
        [
            ("", 0),  # nguồn rỗng
            ("x", 1),  # không còn bản ghi hợp lệ
        ],
    )
    def test_import_data_no_valid_records_does_not_save(self, source, read):
        importer = SpyImporter()
        assert importer.import_data(source) == ImportResult(read, valid=0, failed=read)
        assert not any(step.startswith("save") for step in importer.steps)
        assert importer.steps[-1] == "on_completed"


class FakeStore[T](RecordStore[T]):
    def __init__(self) -> None:
        self.saved: list[T] = []

    def save_all(self, records):
        self.saved.extend(records)


class TestConcreteImporters:
    def test_import_data_csv_saves_valid_customers(self):
        csv = "name,email\r\nAn, an@example.com\r\nBình,sai-email\r\nthiếu cột\r\n"
        store = FakeStore[Customer]()

        result = CsvCustomerImporter(lambda _: csv, store).import_data("customers.csv")

        assert result == ImportResult(read=3, valid=1, failed=2)
        assert store.saved == [Customer("An", "an@example.com")]

    def test_import_data_json_saves_valid_products(self):
        products = """
            [
              { "name": "Bút", "price": 5000 },
              { "name": "Vở", "price": 0 },
              { "price": 1000 },
              { "name": "Thước", "price": "rẻ" },
              { "name": "Tẩy", "price": true },
              null
            ]
            """
        store = FakeStore[Product]()

        result = JsonProductImporter(lambda _: products, store).import_data("products.json")

        assert result == ImportResult(read=6, valid=1, failed=5)
        assert store.saved == [Product("Bút", Decimal(5_000))]

    def test_import_data_any_source_passes_source_to_reader(self):
        requested = []

        def read_text(source: str) -> str:
            requested.append(source)
            return "[]"

        JsonProductImporter(read_text, FakeStore[Product]()).import_data("products.json")

        assert requested == ["products.json"]
