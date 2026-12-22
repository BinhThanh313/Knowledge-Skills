# 06 · Architecture & Code Structure

> Cheatsheet ôn thi tự luận: **N-tier → Clean Architecture → Modular Monolith.**
> Trong mindmap, mục "Clean code" dưới nhánh này được hiểu là **Clean Architecture** (Clean Code đã có ở [phần 01](../01-clean-code/)).
> Ví dụ xuyên suốt: **hệ thống bán hàng online** (Đơn hàng, Sản phẩm, Thanh toán).

## Mục lục

1. [Kiến trúc phần mềm là gì?](#1-kiến-trúc-phần-mềm-là-gì)
2. [N-tier / N-layer](#2-n-tier--n-layer)
3. [Clean Architecture](#3-clean-architecture)
4. [Modular Monolith](#4-modular-monolith)
5. [So sánh tổng hợp](#5-so-sánh-tổng-hợp)
6. [Câu hỏi tự luận thường gặp](#6-câu-hỏi-tự-luận-thường-gặp)
7. [Bài luyện viết tay](#7-bài-luyện-viết-tay)

---

## 1. Kiến trúc phần mềm là gì?

**Định nghĩa:** Cách **tổ chức các thành phần** của hệ thống và **quan hệ giữa chúng**; là những quyết định **khó thay đổi về sau**.

**Mục tiêu của kiến trúc tốt:**
- **Tách biệt mối quan tâm** (Separation of Concerns): giao diện, nghiệp vụ, dữ liệu không trộn lẫn.
- **Dễ thay đổi**: đổi database, đổi UI mà nghiệp vụ không phải sửa.
- **Dễ test**: nghiệp vụ test được mà không cần DB, web server.
- **Dễ hiểu**: người mới nhìn cấu trúc thư mục là biết hệ thống làm gì.

**Hai khái niệm đo chất lượng:**

| | Ý nghĩa | Mong muốn |
|-|---------|-----------|
| **Coupling** (liên kết) | Mức độ các module phụ thuộc nhau | **Thấp** (loose coupling) |
| **Cohesion** (gắn kết) | Mức độ các phần trong một module cùng phục vụ một mục đích | **Cao** (high cohesion) |

---

## 2. N-tier / N-layer

### Phân biệt Layer và Tier (hay bị hỏi)

| | **Layer** (tầng logic) | **Tier** (tầng vật lý) |
|-|------------------------|------------------------|
| Là gì | Cách **tổ chức code** | Cách **triển khai** lên máy/tiến trình khác nhau |
| Ví dụ | Presentation, Business, Data Access trong **cùng một project** | Trình duyệt / Web server / Database server trên **3 máy** |

Một ứng dụng 3-layer có thể chạy trên 1 tier (tất cả trên một máy) hoặc 3 tier.

### Kiến trúc 3-layer kinh điển

```mermaid
flowchart TD
    P["Presentation Layer<br/>Controller, View, API"] --> B["Business Logic Layer (BLL)<br/>Service, quy tắc nghiệp vụ"]
    B --> D["Data Access Layer (DAL)<br/>Repository, EF Core, SQL"]
    D --> DB[(Database)]
```

| Layer | Trách nhiệm | Ví dụ |
|-------|-------------|-------|
| **Presentation** | Nhận request, hiển thị / trả response, validate định dạng | `OrdersController` |
| **Business Logic** | Quy tắc nghiệp vụ, điều phối | `OrderService.PlaceOrder()` |
| **Data Access** | Đọc / ghi dữ liệu | `OrderRepository`, `DbContext` |

**Quy tắc:** Mỗi layer **chỉ gọi layer ngay dưới** nó. Phụ thuộc đi **từ trên xuống**.

### Cấu trúc thư mục

```text
Shop.sln
├── Shop.Web/            # Presentation: Controllers, Views
├── Shop.Business/       # BLL: Services, DTOs
└── Shop.DataAccess/     # DAL: Repositories, DbContext, Entities
```

### Ưu / nhược

| Ưu | Nhược |
|----|-------|
| Đơn giản, dễ hiểu, phổ biến | **Business phụ thuộc Data Access** → nghiệp vụ gắn với database |
| Tách biệt rõ trách nhiệm cơ bản | Khó test BLL mà không có DB (nếu không dùng interface) |
| Phù hợp CRUD, dự án nhỏ – vừa | Dễ thành "anemic": service chỉ chuyển tiếp xuống repository |
| | Thêm một tính năng phải sửa **mọi layer** |

---

## 3. Clean Architecture

Do **Robert C. Martin** đề xuất (2012). Cùng họ với **Hexagonal Architecture** (Ports & Adapters) và **Onion Architecture**.

### Ý tưởng cốt lõi: Dependency Rule

> **Phụ thuộc trong code chỉ được hướng VÀO TRONG.** Vòng trong không biết gì về vòng ngoài.

```mermaid
flowchart TB
    subgraph L4["Frameworks & Drivers: Web, DB, UI, thiết bị ngoài"]
        subgraph L3["Interface Adapters: Controllers, Presenters, Repositories"]
            subgraph L2["Application / Use Cases: quy tắc nghiệp vụ của ứng dụng"]
                L1["Entities / Domain: quy tắc nghiệp vụ cốt lõi"]
            end
        end
    end
```

| Vòng | Chứa | Phụ thuộc vào |
|------|------|---------------|
| **Domain** (Entities) | Entity, Value Object, quy tắc nghiệp vụ cốt lõi (vd. "đơn hàng phải có ít nhất 1 sản phẩm") | **Không gì cả** |
| **Application** (Use Cases) | Use case (`PlaceOrder`), **interface** cho thứ bên ngoài (`IOrderRepository`, `IEmailSender`), DTO | Domain |
| **Infrastructure** | **Cài đặt** các interface: EF Core repository, gửi email, gọi cổng thanh toán | Application, Domain |
| **Presentation** (Web API) | Controller, cấu hình DI | Application (+ Infrastructure để đăng ký DI) |

### Đảo ngược phụ thuộc: điểm khác biệt với N-tier

```mermaid
flowchart LR
    subgraph "N-tier"
        B1[Business] --> D1[DataAccess]
    end
    subgraph "Clean Architecture"
        A2["Application<br/>định nghĩa IOrderRepository"]
        I2["Infrastructure<br/>OrderRepository : IOrderRepository"] --> A2
    end
```

Trong N-tier, Business **gọi xuống** Data Access. Trong Clean Architecture, Application **định nghĩa interface**, Infrastructure **cài đặt** nó → mũi tên phụ thuộc bị **đảo ngược** (đây chính là **DIP** trong SOLID).

### Code minh họa

```csharp
// ── Domain: không phụ thuộc gì ──
public class Order
{
    private readonly List<OrderItem> _items = new();
    public int Id { get; private set; }
    public IReadOnlyList<OrderItem> Items => _items;

    public void AddItem(int productId, int quantity, decimal price)
    {
        if (quantity <= 0) throw new DomainException("Số lượng phải > 0");
        _items.Add(new OrderItem(productId, quantity, price));
    }

    public decimal Total => _items.Sum(i => i.Quantity * i.Price);
}

// ── Application: use case + interface (port) ──
public interface IOrderRepository { Task AddAsync(Order order); }

public class PlaceOrderHandler(IOrderRepository repo)
{
    public async Task<int> Handle(PlaceOrderCommand cmd)
    {
        var order = new Order();
        foreach (var i in cmd.Items) order.AddItem(i.ProductId, i.Quantity, i.Price);
        await repo.AddAsync(order);
        return order.Id;
    }
}

// ── Infrastructure: cài đặt (adapter) ──
public class EfOrderRepository(ShopDbContext db) : IOrderRepository
{
    public async Task AddAsync(Order order)
    {
        db.Orders.Add(order);
        await db.SaveChangesAsync();
    }
}

// ── Presentation: controller mỏng ──
[HttpPost]
public async Task<IActionResult> Create(PlaceOrderCommand cmd, [FromServices] PlaceOrderHandler handler)
    => Created("", await handler.Handle(cmd));
```

### Cấu trúc thư mục

```text
Shop.sln
├── src/
│   ├── Shop.Domain/           # Entities, Value Objects, Domain Exceptions
│   ├── Shop.Application/      # Use cases, Interfaces (ports), DTOs, Validators
│   ├── Shop.Infrastructure/   # EF Core, Repositories, Email, Payment (adapters)
│   └── Shop.WebApi/           # Controllers, Program.cs (DI)
└── tests/
    ├── Shop.Domain.Tests/
    └── Shop.Application.Tests/   # test use case với fake repository, không cần DB
```

**Tham chiếu project:** `WebApi → Application, Infrastructure` · `Infrastructure → Application` · `Application → Domain` · `Domain → (không)`

### Ưu / nhược

| Ưu | Nhược |
|----|-------|
| Nghiệp vụ **độc lập** framework, DB, UI | Nhiều project, nhiều lớp trung gian, nhiều mapping DTO |
| **Dễ test**: test use case không cần DB | Thừa cho ứng dụng CRUD đơn giản |
| Đổi DB / framework ít ảnh hưởng | Đường cong học tập cao |
| Nghiệp vụ tập trung, dễ tìm | Vẫn chia theo **kỹ thuật** (tầng), một tính năng nằm rải ở 4 project |

**Liên hệ design pattern:** Repository, Adapter (Infrastructure), Facade (use case), Strategy, Dependency Injection.

---

## 4. Modular Monolith

### Định nghĩa

**Một ứng dụng triển khai duy nhất** (monolith) nhưng bên trong được **chia thành các module độc lập theo nghiệp vụ** (business capability), mỗi module có **ranh giới rõ ràng** và chỉ giao tiếp qua **public API** của nhau.

### Ba kiểu kiến trúc

```mermaid
flowchart LR
    subgraph M["Monolith truyền thống"]
        X["Code trộn lẫn<br/>gọi chéo tùy ý"]
    end
    subgraph MM["Modular Monolith"]
        direction TB
        O[Orders] -.public API.-> C[Catalog]
        O -.event.-> P[Payments]
    end
    subgraph MS["Microservices"]
        direction TB
        S1[Orders svc] -.HTTP/queue.-> S2[Catalog svc]
        S1 -.HTTP/queue.-> S3[Payments svc]
    end
```

| | Monolith truyền thống | **Modular Monolith** | Microservices |
|-|-----------------------|----------------------|---------------|
| Triển khai | 1 đơn vị | **1 đơn vị** | Nhiều service độc lập |
| Ranh giới | Mờ, gọi chéo tùy ý | **Rõ ràng theo module** | Rõ ràng (qua mạng) |
| Giao tiếp | Gọi hàm trực tiếp | **Gọi hàm qua public API / event trong bộ nhớ** | HTTP, gRPC, message queue |
| Database | Chung, ai cũng truy cập mọi bảng | Chung server nhưng **mỗi module một schema riêng** | Mỗi service một DB |
| Transaction | Đơn giản | Đơn giản | Phức tạp (Saga, eventual consistency) |
| Vận hành | Dễ | **Dễ** | Khó (nhiều service, network, monitoring) |
| Mở rộng | Scale cả khối | Scale cả khối | Scale từng service |

**Ý chính:** Modular Monolith lấy **ranh giới rõ ràng** của microservices nhưng giữ **sự đơn giản vận hành** của monolith. Khi cần, một module có thể **tách ra** thành microservice dễ dàng.

### Quy tắc của module

1. **Chia theo nghiệp vụ**, không theo kỹ thuật: `Orders`, `Catalog`, `Payments`, không phải `Controllers`, `Services`.
2. **Đóng gói**: chi tiết bên trong để `internal`; chỉ lộ ra **public API** (interface / contracts).
3. **Không truy cập DB của module khác**: mỗi module sở hữu dữ liệu của mình (schema riêng `orders.*`, `catalog.*`).
4. **Giao tiếp:**
   - **Đồng bộ**: gọi qua interface public (`ICatalogModuleApi.GetProductPrice(id)`) → Facade.
   - **Bất đồng bộ**: phát **integration event** (`OrderPlaced`) cho module khác nghe → Observer.
5. Mỗi module bên trong có thể dùng kiến trúc riêng: module phức tạp dùng Clean Architecture, module CRUD dùng N-tier đơn giản.

### Cấu trúc thư mục

```text
Shop.sln
├── src/
│   ├── Shop.Host/                     # Program.cs: lắp ráp các module, 1 lần deploy
│   ├── Modules/
│   │   ├── Orders/
│   │   │   ├── Shop.Orders.Contracts/ # PUBLIC: interface, DTO, integration events
│   │   │   └── Shop.Orders/           # INTERNAL: domain, use cases, DbContext riêng
│   │   ├── Catalog/
│   │   │   ├── Shop.Catalog.Contracts/
│   │   │   └── Shop.Catalog/
│   │   └── Payments/
│   │       ├── Shop.Payments.Contracts/
│   │       └── Shop.Payments/
│   └── Shared/                        # Tiện ích dùng chung (event bus, base classes)
└── tests/
    └── Shop.ArchitectureTests/        # Test tự động chặn module gọi sai ranh giới
```

**Quy tắc tham chiếu:** `Orders` chỉ được tham chiếu `Catalog.Contracts`, **không** tham chiếu `Catalog`.

### Code minh họa giao tiếp giữa module

```csharp
// Catalog.Contracts: public API
public interface ICatalogApi
{
    Task<decimal?> GetPriceAsync(int productId);
}

// Catalog: cài đặt bên trong, để internal
internal class CatalogApi(CatalogDbContext db) : ICatalogApi
{
    public async Task<decimal?> GetPriceAsync(int productId) =>
        (await db.Products.FindAsync(productId))?.Price;
}

// Orders dùng Catalog qua contract
internal class PlaceOrderHandler(ICatalogApi catalog, IEventBus bus) { ... }

// Bất đồng bộ: Orders phát event, Payments lắng nghe
public record OrderPlacedEvent(int OrderId, decimal Amount);   // nằm trong Orders.Contracts
```

### Kiểm tra ranh giới bằng test kiến trúc

```csharp
[Fact]
public void Orders_ShouldNotDependOn_CatalogInternals()
{
    var result = Types.InAssembly(typeof(PlaceOrderHandler).Assembly)
        .ShouldNot().HaveDependencyOn("Shop.Catalog")       // chỉ được dùng Shop.Catalog.Contracts
        .GetResult();
    Assert.True(result.IsSuccessful);
}
```

(Dùng thư viện **NetArchTest**.)

### Ưu / nhược

| Ưu | Nhược |
|----|-------|
| Ranh giới nghiệp vụ rõ, team làm song song theo module | Cần kỷ luật giữ ranh giới (dễ "rò rỉ" nếu không có test kiến trúc) |
| Đơn giản triển khai, debug, transaction | Vẫn scale cả khối, một lỗi nghiêm trọng làm sập cả ứng dụng |
| Không tốn chi phí mạng giữa module | Chia module sai thì khó sửa |
| Đường lui để tách thành microservices sau | |

---

## 5. So sánh tổng hợp

| Tiêu chí | N-tier | Clean Architecture | Modular Monolith |
|----------|--------|--------------------|------------------|
| Chia code theo | **Kỹ thuật** (tầng ngang) | **Kỹ thuật**, nghiệp vụ ở trung tâm | **Nghiệp vụ** (lát dọc) |
| Hướng phụ thuộc | Trên → dưới, nghiệp vụ phụ thuộc DB | **Vào trong**, nghiệp vụ không phụ thuộc gì | Giữa module: chỉ qua contracts |
| Độ phức tạp | Thấp | Cao | Trung bình – cao |
| Test nghiệp vụ | Khó hơn | Dễ nhất | Dễ (theo module) |
| Phù hợp | CRUD, dự án nhỏ | Nghiệp vụ phức tạp, sống lâu | Hệ thống lớn, nhiều team, có thể tách microservices |

> **Không loại trừ nhau:** Có thể làm **Modular Monolith**, mỗi module bên trong theo **Clean Architecture** hoặc **N-tier** tùy độ phức tạp.

---

## 6. Câu hỏi tự luận thường gặp

<details><summary><b>Câu 1.</b> Trình bày kiến trúc N-tier. Phân biệt layer và tier.</summary>

Bảng layer/tier → vẽ sơ đồ 3 layer → trách nhiệm từng layer → cấu trúc thư mục → ưu/nhược.
</details>

<details><summary><b>Câu 2.</b> Clean Architecture là gì? Dependency Rule là gì?</summary>

Vẽ 4 vòng tròn đồng tâm → phát biểu dependency rule → bảng vòng/chứa gì/phụ thuộc gì → giải thích cách đảo ngược phụ thuộc bằng interface (DIP) → cấu trúc project → ưu/nhược.
</details>

<details><summary><b>Câu 3.</b> So sánh N-tier và Clean Architecture.</summary>

Vẽ hai sơ đồ phụ thuộc cạnh nhau (Business → DAL vs Infrastructure → Application). Nhấn mạnh: N-tier nghiệp vụ phụ thuộc DB; Clean Architecture DB phụ thuộc nghiệp vụ.
</details>

<details><summary><b>Câu 4.</b> Modular Monolith là gì? So sánh với Monolith và Microservices.</summary>

Định nghĩa → bảng so sánh 3 kiểu → quy tắc module (chia theo nghiệp vụ, đóng gói, schema riêng, giao tiếp qua contracts/event) → cấu trúc thư mục → khi nào chọn.
</details>

<details><summary><b>Câu 5.</b> Với dự án X, bạn chọn kiến trúc nào? Vì sao?</summary>

Phân tích: quy mô team, độ phức tạp nghiệp vụ, yêu cầu scale, thời gian. Ví dụ: startup 3 người, CRUD → N-tier; sản phẩm 20 người, nhiều nghiệp vụ → Modular Monolith + Clean Architecture trong module phức tạp. Luôn nêu **đánh đổi**.
</details>

---

## 7. Bài luyện viết tay

1. Vẽ sơ đồ Clean Architecture cho chức năng **"Đăng ký khóa học"**: ghi tên class cụ thể ở từng vòng (entity, use case, interface, repository, controller).
2. Chia hệ thống **quản lý bệnh viện** thành các module cho Modular Monolith. Với mỗi module: tên, trách nhiệm, public API, event phát ra.
3. Kẻ bảng so sánh 3 kiến trúc theo 5 tiêu chí, không nhìn tài liệu.

Tiếp theo: [07 · Architecture Documentation](../07-architecture-documentation/)
