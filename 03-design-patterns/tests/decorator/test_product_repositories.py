from design_patterns.decorator.example.product_repositories import (
    CachedProductRepository,
    InMemoryProductRepository,
    LoggingProductRepository,
    Product,
    ProductRepository,
)

PEN = Product(1, "Bút")


class CountingRepository(ProductRepository):
    """Object gốc giả: đếm số lần bị gọi."""

    def __init__(self, product: Product | None) -> None:
        self._product = product
        self.calls = 0

    def get_by_id(self, product_id: int) -> Product | None:
        self.calls += 1
        return self._product


def test_get_by_id_cached_same_id_twice_calls_inner_once():
    inner = CountingRepository(PEN)
    repository = CachedProductRepository(inner)

    assert repository.get_by_id(1) is PEN
    assert repository.get_by_id(1) is PEN

    assert inner.calls == 1


def test_get_by_id_cached_missing_product_asks_inner_again():
    inner = CountingRepository(product=None)
    repository = CachedProductRepository(inner)

    assert repository.get_by_id(1) is None
    assert repository.get_by_id(1) is None

    assert inner.calls == 2


def test_get_by_id_logging_returns_inner_result_and_logs():
    logs = []
    repository = LoggingProductRepository(CountingRepository(PEN), logs.append)

    assert repository.get_by_id(1) is PEN

    assert len(logs) == 1
    assert logs[0].startswith("get_by_id(1)")


def test_get_by_id_logging_outside_cache_logs_every_call():
    logs = []
    inner = CountingRepository(PEN)
    repository = LoggingProductRepository(CachedProductRepository(inner), logs.append)

    repository.get_by_id(1)
    repository.get_by_id(1)

    assert len(logs) == 2
    assert inner.calls == 1


def test_get_by_id_logging_inside_cache_logs_only_cache_misses():
    logs = []
    repository = CachedProductRepository(
        LoggingProductRepository(InMemoryProductRepository([PEN]), logs.append)
    )

    repository.get_by_id(1)
    repository.get_by_id(1)

    assert len(logs) == 1
