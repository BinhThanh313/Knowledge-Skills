from abc import ABC, abstractmethod
from decimal import Decimal


class Beverage(ABC):
    @property
    @abstractmethod
    def description(self) -> str: ...

    @property
    @abstractmethod
    def topping_count(self) -> int: ...

    @property
    @abstractmethod
    def allows_extra_shot(self) -> bool: ...

    @abstractmethod
    def cost(self) -> Decimal: ...


class MilkTea(Beverage):
    description = "Trà sữa"
    topping_count = 0
    allows_extra_shot = False

    def cost(self) -> Decimal:
        return Decimal(30_000)


class Coffee(Beverage):
    description = "Cà phê"
    topping_count = 0
    allows_extra_shot = True

    def cost(self) -> Decimal:
        return Decimal(25_000)


class Topping(Beverage):
    """Decorator gốc của mọi topping: cộng tiền, cộng mô tả và giữ giới hạn số topping."""

    MAX_TOPPINGS = 3

    name: str
    price: Decimal

    def __init__(self, inner: Beverage) -> None:
        if inner.topping_count >= self.MAX_TOPPINGS:
            raise ValueError(f"Mỗi ly tối đa {self.MAX_TOPPINGS} topping.")
        self._inner = inner

    @property
    def description(self) -> str:
        return f"{self._inner.description} + {self.name}"

    @property
    def topping_count(self) -> int:
        return self._inner.topping_count + 1

    @property
    def allows_extra_shot(self) -> bool:
        return self._inner.allows_extra_shot

    def cost(self) -> Decimal:
        return self._inner.cost() + self.price


class Pearl(Topping):
    name = "trân châu"
    price = Decimal(5_000)


class CheeseFoam(Topping):
    name = "kem phô mai"
    price = Decimal(10_000)


class ExtraShot(Topping):
    name = "extra shot"
    price = Decimal(8_000)

    def __init__(self, inner: Beverage) -> None:
        if not inner.allows_extra_shot:
            raise ValueError("Extra shot chỉ dùng cho cà phê.")
        super().__init__(inner)


class SizeL(Beverage):
    """Tăng 20% trên giá của những gì nó bọc, nên vị trí bọc ảnh hưởng tới tổng tiền."""

    _PRICE_MULTIPLIER = Decimal("1.2")

    def __init__(self, inner: Beverage) -> None:
        self._inner = inner

    @property
    def description(self) -> str:
        return f"{self._inner.description} (size L)"

    @property
    def topping_count(self) -> int:
        return self._inner.topping_count

    @property
    def allows_extra_shot(self) -> bool:
        return self._inner.allows_extra_shot

    def cost(self) -> Decimal:
        return self._inner.cost() * self._PRICE_MULTIPLIER
