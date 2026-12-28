from decimal import Decimal

import pytest

from design_patterns.strategy.example.shipping import (
    Checkout,
    ExpressShipping,
    FreeShipping,
    Order,
    ShippingStrategy,
    StandardShipping,
)


def order(subtotal: int = 100_000, weight_kg: int = 1) -> Order:
    return Order(Decimal(subtotal), Decimal(weight_kg))


@pytest.mark.parametrize(("weight_kg", "expected"), [(0, 15_000), (2, 25_000)])
def test_calculate_fee_standard_returns_base_plus_per_kg(weight_kg, expected):
    assert StandardShipping().calculate_fee(order(weight_kg=weight_kg)) == expected


@pytest.mark.parametrize(("weight_kg", "expected"), [(0, 40_000), (2, 60_000)])
def test_calculate_fee_express_returns_base_plus_per_kg(weight_kg, expected):
    assert ExpressShipping().calculate_fee(order(weight_kg=weight_kg)) == expected


@pytest.mark.parametrize(
    ("subtotal", "expected"),
    [
        (500_000, 0),  # đúng ngưỡng: miễn phí
        (499_999, 20_000),  # dưới ngưỡng: dùng strategy dự phòng
    ],
)
def test_calculate_fee_free_shipping_applies_from_threshold(subtotal, expected):
    strategy = FreeShipping(threshold=Decimal(500_000), fallback=StandardShipping())
    assert strategy.calculate_fee(order(subtotal)) == expected


class FixedFee(ShippingStrategy):
    """Strategy giả: cô lập Checkout khỏi công thức tính phí thật."""

    def __init__(self, fee: int) -> None:
        self._fee = Decimal(fee)

    def calculate_fee(self, order: Order) -> Decimal:
        return self._fee


def test_total_any_strategy_adds_fee_to_subtotal():
    assert Checkout(FixedFee(10_000)).total(order(100_000)) == 110_000


def test_total_swapped_strategy_changes_without_changing_checkout():
    assert Checkout(StandardShipping()).total(order(100_000)) == 120_000
    assert Checkout(ExpressShipping()).total(order(100_000)) == 150_000
