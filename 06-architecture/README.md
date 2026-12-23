# Architecture & Code Structure

**Kiến trúc phần mềm**: cách tổ chức các thành phần và quan hệ giữa chúng; gồm các quyết định khó đổi về sau. Mục tiêu: tách biệt mối quan tâm (Separation of Concerns), dễ đổi DB/UI, dễ test, dễ hiểu.

Đo chất lượng bằng hai chỉ số: Coupling (mức phụ thuộc giữa các module — cần thấp) và Cohesion (mức gắn kết trong một module — cần cao).

## N-tier / N-layer
- **Layer** (tầng logic): cách tổ chức code (Presentation, BLL, DAL trong cùng một project).
- **Tier** (tầng vật lý): cách triển khai lên máy/tiến trình khác nhau (browser, web server, DB server). 3-layer có thể chạy trên 1 tier hoặc 3 tier.

```mermaid
flowchart TD
    P["Presentation (Controller, API)"] --> B["Business Logic (Service)"]
    B --> D["Data Access (Repository, EF Core)"]
    D --> DB[(Database)]
```

- Presentation: nhận request, validate định dạng, trả response (`OrdersController`).
- Business Logic (BLL): quy tắc nghiệp vụ, điều phối (`OrderService`).
- Data Access (DAL): đọc/ghi dữ liệu (`OrderRepository`, `DbContext`).

Quy tắc: mỗi layer chỉ gọi layer ngay dưới.

```text
Shop.sln
├── Shop.Web/         # Presentation: Controllers, Views
├── Shop.Business/    # BLL: Services, DTOs
└── Shop.DataAccess/  # DAL: Repositories, DbContext, Entities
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
        A2["Application (IOrderRepository)"]
        I2["Infrastructure (OrderRepository)"] --> A2
    end
```

Đảo ngược phụ thuộc (DIP): Application định nghĩa `IOrderRepository`, Infrastructure cài đặt nó.
Ánh xạ sang 4 project .NET: `WebApi → Application, Infrastructure` (`WebApi` chỉ tham chiếu `Infrastructure` để đăng ký DI ở Composition Root), `Infrastructure → Application`, `Application → Domain`, `Domain → (không)`.

```text
Shop.sln
├── src/
│   ├── Shop.Domain/           # Entities, Value Objects, Domain Exceptions
│   ├── Shop.Application/      # Use cases, Interfaces (ports), DTOs
│   ├── Shop.Infrastructure/   # EF Core, Repositories, Email, Payment (adapters)
│   └── Shop.WebApi/           # Controllers, Program.cs (DI)
└── tests/
    └── Shop.Application.Tests/
```

```csharp
// Domain
class Order { public void AddItem(int pid, int qty, decimal p) { if (qty <= 0) throw new Exception(); } }
// Application
interface IOrderRepository { Task AddAsync(Order order); }
class PlaceOrderHandler(IOrderRepository repo) { public Task Handle(Order o) => repo.AddAsync(o); }
// Infrastructure
class EfOrderRepository(ShopDbContext db) : IOrderRepository {
    public Task AddAsync(Order o) { db.Orders.Add(o); return db.SaveChangesAsync(); }
}
// Presentation
app.MapPost("/orders", (Order o, PlaceOrderHandler h) => h.Handle(o));
```

| Ưu | Nhược |
| --- | --- |
| Nghiệp vụ độc lập DB/framework, dễ test không DB | Nhiều project, mapping DTO, thừa cho CRUD đơn giản |
| Đổi DB/framework ít ảnh hưởng | Chia theo tầng kỹ thuật nên 1 tính năng rải ở 4 project |

## Modular Monolith
**Modular Monolith**: một ứng dụng triển khai duy nhất nhưng bên trong chia thành các module độc lập theo nghiệp vụ, giao tiếp qua public API hoặc event trong bộ nhớ.

```mermaid
flowchart LR
    subgraph M["Monolith truyền thống"]
        X["Code trộn lẫn<br/>gọi chéo tùy ý"]
    end
    subgraph MM["Modular Monolith"]
        O[Orders] -- ICatalogApi --> C[Catalog]
        O -- IPaymentsApi --> P[Payments]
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
2. Đóng gói: code bên trong để `internal`, chỉ mở `*.Contracts` (interface, DTO, integration event).
3. Mỗi module sở hữu dữ liệu riêng (schema `orders.*`, `catalog.*`, `payments.*`), không query DB module khác.
4. Giao tiếp đồng bộ qua interface (`ICatalogApi`, `IPaymentsApi`), bất đồng bộ qua event (`OrderPaidEvent`); dùng test kiến trúc (NetArchTest) để chặn `Orders` tham chiếu `Shop.Catalog`.

```text
Shop.sln
├── src/
│   ├── Shop.Host/
│   ├── Modules/
│   │   ├── Orders/    (Shop.Orders.Contracts/, Shop.Orders/)
│   │   ├── Catalog/   (Shop.Catalog.Contracts/, Shop.Catalog/)
│   │   └── Payments/  (Shop.Payments.Contracts/, Shop.Payments/)
│   └── Shared/
└── tests/
    └── Shop.ArchitectureTests/
```

```csharp
// Shop.Catalog.Contracts (public)
public interface ICatalogApi { Task<decimal?> GetPriceAsync(int productId); }
// Shop.Payments.Contracts (public)
public record OrderPaidEvent(int OrderId, decimal Amount);
// Shop.Catalog (internal)
internal class CatalogApi(CatalogDbContext db) : ICatalogApi {
    public async Task<decimal?> GetPriceAsync(int id) => (await db.Products.FindAsync(id))?.Price;
}
// NetArchTest: chặn Orders tham chiếu trực tiếp Shop.Catalog
Types.InAssembly(typeof(PlaceOrderHandler).Assembly).ShouldNot().HaveDependencyOn("Shop.Catalog");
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

## Bài tập
1. Vẽ sơ đồ Clean Architecture cho chức năng đăng ký khóa học (tên class ở từng vòng).
2. Chia hệ thống quản lý bệnh viện thành các module Modular Monolith (tên, trách nhiệm, public API, event).
3. Kẻ bảng so sánh 3 kiến trúc theo 5 tiêu chí.
