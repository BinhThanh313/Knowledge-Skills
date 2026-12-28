# Architecture & Code Structure

**Kiến trúc phần mềm**: cách tổ chức các thành phần và quan hệ giữa chúng; gồm các quyết định khó đổi về sau. Mục tiêu: tách biệt mối quan tâm (Separation of Concerns), dễ đổi DB/UI, dễ test, dễ hiểu.

Đo chất lượng bằng hai chỉ số: Coupling (mức phụ thuộc giữa các module — cần thấp) và Cohesion (mức gắn kết trong một module — cần cao).

## N-tier / N-layer
- **Layer** (tầng logic): cách tổ chức code (Presentation, BLL, DAL trong cùng một project).
- **Tier** (tầng vật lý): cách triển khai lên máy/tiến trình khác nhau (browser, web server, DB server). 3-layer có thể chạy trên 1 tier hoặc 3 tier.

```mermaid
flowchart TD
    P["Presentation (Controller, API)"] --> B["Business Logic (Service)"]
    B --> D["Data Access (Repository, SQLAlchemy)"]
    D --> DB[(Database)]
```

- Presentation: nhận request, validate định dạng, trả response (`orders_router`).
- Business Logic (BLL): quy tắc nghiệp vụ, điều phối (`OrderService`).
- Data Access (DAL): đọc/ghi dữ liệu (`OrderRepository`, `Session`).

Quy tắc: mỗi layer chỉ gọi layer ngay dưới.

```text
shop/
├── web/          # Presentation: routers, templates
├── business/     # BLL: services, DTOs
└── data_access/  # DAL: repositories, session, models
```

| Ưu | Nhược |
| --- | --- |
| Đơn giản, dễ hiểu, hợp CRUD nhỏ–vừa | Business phụ thuộc Data Access (khó test không DB) |
| Tách trách nhiệm cơ bản | Dễ anemic (service chỉ chuyển tiếp xuống repo); thêm tính năng phải sửa mọi layer |

## Clean Architecture
Do Robert C. Martin đề xuất (cùng họ Hexagonal/Ports & Adapters và Onion).
**Dependency Rule**: phụ thuộc chỉ được hướng vào trong; vòng trong không biết vòng ngoài.

```mermaid
flowchart TB
    subgraph L4["Frameworks & Drivers (Web, DB, UI)"]
        subgraph L3["Interface Adapters (Controllers, Repositories)"]
            subgraph L2["Application / Use Cases (handler, port interface, DTO)"]
                L1["Domain / Entities (quy tắc nghiệp vụ)"]
            end
        end
    end
```

```mermaid
flowchart LR
    subgraph "N-tier"
        B1[Business] --> D1[DataAccess]
    end
    subgraph "Clean Architecture"
        A2["Application (OrderRepository)"]
        I2["Infrastructure (SqlAlchemyOrderRepository)"] --> A2
    end
```

Đảo ngược phụ thuộc (DIP): Application định nghĩa `OrderRepository`, Infrastructure cài đặt nó.
Ánh xạ sang 4 package Python: `web_api → application, infrastructure` (`web_api` chỉ import `infrastructure` để ghép dependency ở Composition Root), `infrastructure → application`, `application → domain`, `domain → (không)`.

```text
pyproject.toml
├── src/shop/
│   ├── domain/           # Entities, Value Objects, Domain Exceptions
│   ├── application/      # Use cases, Interfaces (ports), DTOs
│   ├── infrastructure/   # SQLAlchemy, Repositories, Email, Payment (adapters)
│   └── web_api/          # Routers, main.py (ghép dependency)
└── tests/
    └── application/
```

```python
# shop/domain
class Order:
    def add_item(self, product_id: int, quantity: int, price: Decimal) -> None:
        if quantity <= 0:
            raise ValueError("Số lượng phải lớn hơn 0")
        ...


# shop/application
class OrderRepository(ABC):
    @abstractmethod
    async def add(self, order: Order) -> None: ...


class PlaceOrderHandler:
    def __init__(self, repo: OrderRepository) -> None:
        self._repo = repo

    async def handle(self, order: Order) -> None:
        await self._repo.add(order)


# shop/infrastructure
class SqlAlchemyOrderRepository(OrderRepository):
    def __init__(self, session: AsyncSession) -> None:
        self._session = session

    async def add(self, order: Order) -> None:
        self._session.add(order)
        await self._session.commit()


# shop/web_api
@app.post("/orders")
async def place_order(
    request: PlaceOrderRequest, handler: Annotated[PlaceOrderHandler, Depends(get_handler)]
) -> None:
    await handler.handle(request.to_order())
```

| Ưu | Nhược |
| --- | --- |
| Nghiệp vụ độc lập DB/framework, dễ test không DB | Nhiều package, mapping DTO, thừa cho CRUD đơn giản |
| Đổi DB/framework ít ảnh hưởng | Chia theo tầng kỹ thuật nên 1 tính năng rải ở 4 package |

## Modular Monolith
**Modular Monolith**: một ứng dụng triển khai duy nhất nhưng bên trong chia thành các module độc lập theo nghiệp vụ, giao tiếp qua public API hoặc event trong bộ nhớ.

```mermaid
flowchart LR
    subgraph M["Monolith truyền thống"]
        X["Code trộn lẫn<br/>gọi chéo tùy ý"]
    end
    subgraph MM["Modular Monolith"]
        O[Orders] -- CatalogApi --> C[Catalog]
        O -- PaymentsApi --> P[Payments]
        P -. OrderPaid .-> O
    end
    subgraph MS["Microservices"]
        S1[Orders svc] -. HTTP/Queue .-> S2[Catalog svc]
        S1 -. HTTP/Queue .-> S3[Payments svc]
    end
```

| Tiêu chí | Monolith truyền thống | Modular Monolith | Microservices |
| --- | --- | --- | --- |
| Triển khai | 1 đơn vị | 1 đơn vị | Nhiều service độc lập |
| Ranh giới | Mờ, gọi chéo tùy ý | Rõ theo module | Rõ (qua mạng) |
| Giao tiếp | Gọi trực tiếp | Public API / event trong bộ nhớ | HTTP, gRPC, message queue |
| Database | Chung | Chung server, mỗi module một schema | Mỗi service một DB |
| Transaction / Vận hành | Đơn giản / Dễ | Đơn giản / Dễ | Phức tạp (Saga) / Khó |
| Mở rộng | Scale cả khối | Scale cả khối | Scale từng service |

Quy tắc module:
1. Chia theo nghiệp vụ (`Orders`, `Catalog`, `Payments`), không theo kỹ thuật.
2. Đóng gói: code bên trong đặt trong module có tên bắt đầu bằng `_`, chỉ mở `contracts.py` (interface, DTO, integration event). Python không cấm import phần nội bộ, nên cần quy tắc 4 để chặn.
3. Mỗi module sở hữu dữ liệu riêng (schema `orders.*`, `catalog.*`, `payments.*`), không query DB module khác.
4. Giao tiếp đồng bộ qua interface (`CatalogApi`, `PaymentsApi`), bất đồng bộ qua event (`OrderPaidEvent`); dùng test kiến trúc (import-linter) để chặn `orders` import phần nội bộ của `catalog`.

```text
pyproject.toml          # kèm cấu hình import-linter
├── src/shop/
│   ├── main.py
│   ├── orders/    (contracts.py, _api.py, _models.py)
│   ├── catalog/   (contracts.py, _api.py, _models.py)
│   ├── payments/  (contracts.py, _api.py, _models.py)
│   └── shared/
└── tests/
```

```python
# shop/catalog/contracts.py (public)
class CatalogApi(ABC):
    @abstractmethod
    async def get_price(self, product_id: int) -> Decimal | None: ...


# shop/payments/contracts.py (public)
@dataclass(frozen=True)
class OrderPaidEvent:
    order_id: int
    amount: Decimal


# shop/catalog/_api.py (nội bộ)
class SqlCatalogApi(CatalogApi):
    def __init__(self, session: AsyncSession) -> None:
        self._session = session

    async def get_price(self, product_id: int) -> Decimal | None:
        product = await self._session.get(Product, product_id)
        return product.price if product else None
```

Cấu hình import-linter trong `pyproject.toml`, chạy bằng lệnh `lint-imports`:

```toml
[tool.importlinter]
root_package = "shop"

[[tool.importlinter.contracts]]
name = "orders chỉ dùng contracts của catalog"
type = "forbidden"
source_modules = ["shop.orders"]
forbidden_modules = ["shop.catalog._api", "shop.catalog._models"]
```

| Ưu | Nhược |
| --- | --- |
| Ranh giới rõ, dễ triển khai/debug/transaction | Cần kỷ luật (dễ rò rỉ nếu không có test kiến trúc) |
| Không tốn chi phí mạng; dễ tách microservice sau | Scale cả khối; chia module sai khó sửa |

## So sánh tổng hợp

| Tiêu chí | N-tier | Clean Architecture | Modular Monolith |
| --- | --- | --- | --- |
| Chia theo | Kỹ thuật (tầng ngang) | Kỹ thuật (nghiệp vụ ở tâm) | Nghiệp vụ (lát dọc) |
| Hướng phụ thuộc | Trên → dưới | Vào trong | Chỉ qua contracts |
| Độ phức tạp / Test nghiệp vụ | Thấp / Khó hơn | Cao / Dễ nhất | Trung bình–cao / Dễ |
| Phù hợp | CRUD, dự án nhỏ | Nghiệp vụ phức tạp, sống lâu | Hệ thống lớn, nhiều team |

Các kiểu không loại trừ nhau: một Modular Monolith có thể dùng Clean Architecture cho module phức tạp và N-tier cho module CRUD.

## Câu hỏi hay ra
1. Phân biệt layer và tier, trình bày N-tier.
   - Layer là tầng logic (code), tier là tầng vật lý (triển khai); vẽ 3 layer, trách nhiệm từng layer, ưu/nhược.
2. Clean Architecture và Dependency Rule là gì?
   - Vẽ 4 vòng, phát biểu phụ thuộc hướng vào trong, giải thích đảo ngược phụ thuộc (DIP) so với N-tier.
3. Modular Monolith là gì? So sánh với Monolith và Microservices.
   - Định nghĩa, kẻ bảng so sánh 3 kiểu, nêu quy tắc đóng gói, schema riêng, giao tiếp qua contracts/event.
4. Chọn kiến trúc cho dự án X.
   - Dựa vào quy mô team, độ phức tạp nghiệp vụ, yêu cầu scale và nêu đánh đổi (CRUD nhỏ → N-tier; nhiều team/nghiệp vụ → Modular Monolith).
