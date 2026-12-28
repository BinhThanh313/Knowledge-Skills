from abc import ABC, abstractmethod
from collections.abc import Callable
from dataclasses import dataclass
from enum import Enum, auto


class PaymentMethod(Enum):
    MOMO = auto()
    VNPAY = auto()
    COD = auto()


@dataclass(frozen=True)
class PaymentResult:
    success: bool
    message: str


class PaymentGateway(ABC):
    @abstractmethod
    def pay(self, amount: int) -> PaymentResult: ...


# Hai cổng dưới là bản giả lập, dự án thật sẽ gọi API của nhà cung cấp.


class MomoGateway(PaymentGateway):
    def pay(self, amount: int) -> PaymentResult:
        return PaymentResult(True, "Đã thanh toán qua MoMo")


class VnPayGateway(PaymentGateway):
    def pay(self, amount: int) -> PaymentResult:
        return PaymentResult(True, "Đã thanh toán qua VNPay")


class CodGateway(PaymentGateway):
    MAX_AMOUNT = 5_000_000

    # Trả kết quả thất bại thay vì ném lỗi, để client dùng mọi cổng theo cùng một cách (LSP).
    def pay(self, amount: int) -> PaymentResult:
        if amount > self.MAX_AMOUNT:
            return PaymentResult(False, "Đơn vượt hạn mức COD")
        return PaymentResult(True, "Thu tiền khi giao hàng")


class PaymentGatewayFactory:
    """Không biết cổng cụ thể nào: thêm cổng mới chỉ cần gọi register."""

    def __init__(self) -> None:
        self._creators: dict[PaymentMethod, Callable[[], PaymentGateway]] = {}

    def register(self, method: PaymentMethod, create: Callable[[], PaymentGateway]) -> None:
        if method in self._creators:
            raise ValueError(f"Phương thức thanh toán {method.name} đã được đăng ký.")
        self._creators[method] = create

    def create(self, method: PaymentMethod) -> PaymentGateway:
        if method not in self._creators:
            raise LookupError(f"Chưa đăng ký phương thức thanh toán {method.name}.")
        return self._creators[method]()


def create_default_factory() -> PaymentGatewayFactory:
    """Nơi duy nhất biết các cổng cụ thể, gọi một lần khi khởi động ứng dụng."""
    factory = PaymentGatewayFactory()
    factory.register(PaymentMethod.MOMO, MomoGateway)
    factory.register(PaymentMethod.VNPAY, VnPayGateway)
    factory.register(PaymentMethod.COD, CodGateway)
    return factory
