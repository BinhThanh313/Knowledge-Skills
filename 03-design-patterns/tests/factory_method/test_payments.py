import pytest

from design_patterns.factory_method.exercise.payments import (
    CodGateway,
    MomoGateway,
    PaymentGateway,
    PaymentGatewayFactory,
    PaymentMethod,
    PaymentResult,
    VnPayGateway,
    create_default_factory,
)


class FakeGateway(PaymentGateway):
    def pay(self, amount: int) -> PaymentResult:
        return PaymentResult(True, "")


@pytest.mark.parametrize(
    ("method", "expected"),
    [
        (PaymentMethod.MOMO, MomoGateway),
        (PaymentMethod.VNPAY, VnPayGateway),
        (PaymentMethod.COD, CodGateway),
    ],
)
def test_create_default_factory_returns_matching_gateway(method, expected):
    assert type(create_default_factory().create(method)) is expected


def test_create_newly_registered_gateway_works_without_changing_factory():
    factory = PaymentGatewayFactory()
    factory.register(PaymentMethod.MOMO, FakeGateway)
    assert type(factory.create(PaymentMethod.MOMO)) is FakeGateway


def test_create_unregistered_method_raises():
    with pytest.raises(LookupError):
        PaymentGatewayFactory().create(PaymentMethod.MOMO)


def test_register_same_method_twice_raises():
    factory = create_default_factory()
    with pytest.raises(ValueError):
        factory.register(PaymentMethod.COD, FakeGateway)


@pytest.mark.parametrize(("amount", "expected"), [(5_000_000, True), (5_000_001, False)])
def test_pay_cod_around_limit_accepts_only_up_to_limit(amount, expected):
    assert CodGateway().pay(amount).success is expected
