from decimal import Decimal

import pytest

from design_patterns.strategy.exercise.discounts import (
    DiscountedCheckout,
    DiscountStrategy,
    FlatDiscount,
    FreeShippingDiscount,
    NoDiscount,
    TenPercentDiscount,
    discount_from_code,
)
from design_patterns.strategy.example.shipping import Order, ShippingStrategy

SHIPPING_FEE = Decimal(15_000)


@pytest.mark.parametrize(
    ("subtotal", "expected"),
    [
        (100_000, 10_000),
        (500_000, 50_000),  # vừa chạm trần
        (500_010, 50_000),  # vượt trần
    ],
)
def test_calculate_discount_ten_percent_is_capped(subtotal, expected):
    assert TenPercentDiscount().calculate_discount(Decimal(subtotal), SHIPPING_FEE) == expected


@pytest.mark.parametrize(("subtotal", "expected"), [(199_999, 0), (200_000, 20_000)])
def test_calculate_discount_flat_applies_from_minimum(subtotal, expected):
    assert FlatDiscount().calculate_discount(Decimal(subtotal), SHIPPING_FEE) == expected


def test_calculate_discount_free_shipping_equals_shipping_fee():
    discount = FreeShippingDiscount().calculate_discount(Decimal(100_000), SHIPPING_FEE)
    assert discount == SHIPPING_FEE


def test_calculate_discount_no_discount_is_zero():
    assert NoDiscount().calculate_discount(Decimal(100_000), SHIPPING_FEE) == 0


@pytest.mark.parametrize(
    ("code", "expected"),
    [
        ("PERCENT10", TenPercentDiscount),
        ("flat20k", FlatDiscount),
        ("FREESHIP", FreeShippingDiscount),
        (None, NoDiscount),
        ("", NoDiscount),
    ],
)
def test_discount_from_code_known_or_missing_code_returns_matching_strategy(code, expected):
    assert type(discount_from_code(code)) is expected


def test_discount_from_code_unknown_code_raises():
    with pytest.raises(ValueError):
        discount_from_code("SALE99")


class FixedFee(ShippingStrategy):
    def calculate_fee(self, order: Order) -> Decimal:
        return Decimal(10_000)


class FixedDiscount(DiscountStrategy):
    def __init__(self, discount: int) -> None:
        self._discount = Decimal(discount)

    def calculate_discount(self, subtotal: Decimal, shipping_fee: Decimal) -> Decimal:
        return self._discount


@pytest.mark.parametrize(
    ("discount", "expected"),
    [
        (30_000, 80_000),  # 100.000 + 10.000 - 30.000
        (999_999, 0),  # giảm nhiều hơn tổng: không âm
    ],
)
def test_total_with_discount_is_never_negative(discount, expected):
    checkout = DiscountedCheckout(FixedFee(), FixedDiscount(discount))
    assert checkout.total(Order(Decimal(100_000), Decimal(1))) == expected
