import time
from abc import ABC, abstractmethod
from collections.abc import Callable, Iterable
from dataclasses import dataclass


@dataclass(frozen=True)
class Product:
    id: int
    name: str


class ProductRepository(ABC):
    @abstractmethod
    def get_by_id(self, product_id: int) -> Product | None:
        """Trả None khi không có sản phẩm."""


class InMemoryProductRepository(ProductRepository):
    """Object gốc. Dự án thật sẽ đọc từ database."""

    def __init__(self, products: Iterable[Product]) -> None:
        self._products = {product.id: product for product in products}

    def get_by_id(self, product_id: int) -> Product | None:
        return self._products.get(product_id)


class CachedProductRepository(ProductRepository):
    def __init__(self, inner: ProductRepository) -> None:
        self._inner = inner
        self._cache: dict[int, Product] = {}

    def get_by_id(self, product_id: int) -> Product | None:
        if product_id in self._cache:
            return self._cache[product_id]

        product = self._inner.get_by_id(product_id)
        # Không cache kết quả None, để sản phẩm thêm sau này vẫn tìm thấy.
        if product is not None:
            self._cache[product_id] = product
        return product


class LoggingProductRepository(ProductRepository):
    def __init__(self, inner: ProductRepository, log: Callable[[str], object]) -> None:
        self._inner = inner
        self._log = log

    def get_by_id(self, product_id: int) -> Product | None:
        started = time.perf_counter()
        product = self._inner.get_by_id(product_id)
        self._log(f"get_by_id({product_id}) {(time.perf_counter() - started) * 1000:.0f}ms")
        return product
