# Decorator: ví dụ thực tế

## Vấn đề

Muốn thêm cache, log, retry cho `ProductRepository`. Sửa class gốc vi phạm SRP/OCP; dùng kế thừa gây bùng nổ lớp con (`CachedRepo`, `LoggedRepo`, `CachedLoggedRepo`...). Ví dụ đời thực: cà phê đen thêm sữa, đường, kem.

![Cà phê thêm sữa, kem và các repository bọc lồng nhau](decorator.svg)

| Vai trò | Đời thực | Trong code |
| --- | --- | --- |
| Component | "Đồ uống" | `ProductRepository` |
| Concrete Component | Cà phê đen | `InMemoryProductRepository` |
| Decorator | Sữa, kem | `CachedProductRepository`, `LoggingProductRepository` |

## Sơ đồ

```mermaid
classDiagram
    class ProductRepository {
        <<interface>>
        +get_by_id(int product_id) Product
    }
    ProductRepository <|.. InMemoryProductRepository
    ProductRepository <|.. CachedProductRepository
    ProductRepository <|.. LoggingProductRepository
    CachedProductRepository o--> ProductRepository : bọc
    LoggingProductRepository o--> ProductRepository : bọc
```

Decorator vừa implement interface vừa giữ tham chiếu tới interface đó.

## Code

```python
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


repository = LoggingProductRepository(CachedProductRepository(InMemoryProductRepository(products)), log)
```

Code chạy được: [`product_repositories.py`](product_repositories.py)

## Unit test

Test từng decorator với object gốc giả, và test thứ tự bọc vì nó đổi kết quả.

```python
def test_get_by_id_cached_same_id_twice_calls_inner_once():
    inner = CountingRepository(PEN)
    repository = CachedProductRepository(inner)

    assert repository.get_by_id(1) is PEN
    assert repository.get_by_id(1) is PEN

    assert inner.calls == 1


def test_get_by_id_logging_inside_cache_logs_only_cache_misses():
    logs = []
    repository = CachedProductRepository(
        LoggingProductRepository(InMemoryProductRepository([PEN]), logs.append)
    )

    repository.get_by_id(1)
    repository.get_by_id(1)

    assert len(logs) == 1
```

Test đầy đủ: [`test_product_repositories.py`](../../../tests/decorator/test_product_repositories.py). Chạy riêng phần này (từ thư mục `03-design-patterns`):

```bash
python -m pytest tests/decorator
```
