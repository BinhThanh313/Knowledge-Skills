"""Đưa pattern Strategy vào FastAPI: khách chọn cách giao hàng, Checkout không đổi."""

from decimal import Decimal
from enum import StrEnum

from fastapi import FastAPI
from pydantic import BaseModel, Field

from design_patterns.strategy.example.shipping import (
    Checkout,
    ExpressShipping,
    Order,
    ShippingStrategy,
    StandardShipping,
)


class ShippingMethod(StrEnum):
    STANDARD = "standard"
    EXPRESS = "express"


# Thêm cách giao mới: thêm một giá trị ở trên và một dòng ở đây.
SHIPPING_STRATEGIES: dict[ShippingMethod, ShippingStrategy] = {
    ShippingMethod.STANDARD: StandardShipping(),
    ShippingMethod.EXPRESS: ExpressShipping(),
}


class CheckoutRequest(BaseModel):
    subtotal: Decimal = Field(ge=0)
    weight_kg: Decimal = Field(ge=0)
    shipping: ShippingMethod = ShippingMethod.STANDARD


class CheckoutResponse(BaseModel):
    total: Decimal


app = FastAPI(title="Shop: thử design pattern với FastAPI")


@app.post("/checkout", summary="Tính tổng tiền đơn hàng")
def checkout(request: CheckoutRequest) -> CheckoutResponse:
    order = Order(request.subtotal, request.weight_kg)
    strategy = SHIPPING_STRATEGIES[request.shipping]
    return CheckoutResponse(total=Checkout(strategy).total(order))
