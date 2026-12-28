"""Strategy có sẵn trong Python: thuật toán được truyền vào từ ngoài."""

import json
from datetime import date
from decimal import Decimal

from design_patterns.strategy.example.shipping import Order


def by_weight(order: Order) -> Decimal:
    return order.weight_kg


def test_sorted_custom_key_uses_its_ordering():
    heavy = Order(subtotal=Decimal(1), weight_kg=Decimal(9))
    light = Order(subtotal=Decimal(2), weight_kg=Decimal(3))

    assert sorted([heavy, light], key=by_weight) == [light, heavy]


def vietnamese_date(value: date) -> str:
    return value.strftime("%d/%m/%Y")


def test_dumps_swapped_default_changes_date_format():
    order = {"placed_on": date(2025, 9, 2)}
    assert json.dumps(order, default=date.isoformat) == '{"placed_on": "2025-09-02"}'
    assert json.dumps(order, default=vietnamese_date) == '{"placed_on": "02/09/2025"}'
