from decimal import Decimal

import pytest

pytest.importorskip("fastapi", reason='Cài bằng: python -m pip install -e ".[dev,fastapi]"')

from fastapi.testclient import TestClient

from frameworks.fastapi_shop.main import SHIPPING_STRATEGIES, ShippingMethod, app

client = TestClient(app)


@pytest.mark.parametrize(("shipping", "expected"), [("standard", 120_000), ("express", 150_000)])
def test_checkout_shipping_method_selects_strategy(shipping, expected):
    response = client.post(
        "/checkout", json={"subtotal": 100_000, "weight_kg": 1, "shipping": shipping}
    )
    assert response.status_code == 200
    assert Decimal(response.json()["total"]) == expected


def test_checkout_unknown_shipping_method_is_rejected():
    response = client.post(
        "/checkout", json={"subtotal": 100_000, "weight_kg": 1, "shipping": "drone"}
    )
    assert response.status_code == 422


def test_shipping_strategies_cover_every_method():
    assert set(SHIPPING_STRATEGIES) == set(ShippingMethod)
