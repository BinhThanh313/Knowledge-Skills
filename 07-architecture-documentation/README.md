# 07 · Architecture Documentation

> Cheatsheet ôn thi tự luận: **C4 model → Sequence diagram → ER diagram → Component diagram (FE / BE) → State diagram.**
> Tài liệu hóa cho chính hệ thống ở [phần 06](../06-architecture/): **Shop online** (Modular Monolith: Orders, Catalog, Payments).
> Sơ đồ viết bằng Mermaid để GitHub hiển thị; **khi thi vẽ tay** theo đúng ký hiệu ghi trong từng mục.

## Mục lục

1. [Vì sao cần tài liệu kiến trúc?](#1-vì-sao-cần-tài-liệu-kiến-trúc)
2. [C4 Model](#2-c4-model)
3. [Sequence Diagram](#3-sequence-diagram)
4. [ER Diagram](#4-er-diagram)
5. [Component Diagram: Frontend & Backend](#5-component-diagram-frontend--backend)
6. [State Diagram](#6-state-diagram)
7. [Chọn sơ đồ nào?](#7-chọn-sơ-đồ-nào)
8. [Câu hỏi tự luận thường gặp](#8-câu-hỏi-tự-luận-thường-gặp)
9. [Bài luyện viết tay](#9-bài-luyện-viết-tay)

---

## 1. Vì sao cần tài liệu kiến trúc?

- **Giao tiếp**: dev, BA, PM, khách hàng cùng hiểu hệ thống ở mức phù hợp với mình.
- **Onboarding**: người mới nắm hệ thống nhanh.
- **Ra quyết định**: thấy được phụ thuộc, điểm nghẽn, rủi ro trước khi code.
- **Lưu lại lý do**: vì sao chọn công nghệ / thiết kế này (thường ghi trong **ADR**: Architecture Decision Record).

**Nguyên tắc:** Mỗi sơ đồ trả lời **một câu hỏi** cho **một đối tượng người đọc**. Không cố nhồi mọi thứ vào một hình.

| Sơ đồ | Trả lời câu hỏi | Loại |
|-------|-----------------|------|
| C4 | Hệ thống gồm những gì, ở các mức độ phóng to khác nhau? | Tĩnh (cấu trúc) |
| Component (FE/BE) | Bên trong ứng dụng chia thành phần nào? | Tĩnh |
| ER | Dữ liệu được lưu thế nào? | Tĩnh |
| Sequence | Các thành phần **tương tác theo thứ tự** nào trong một luồng? | Động (hành vi) |
| State | Một đối tượng **thay đổi trạng thái** ra sao? | Động |

---

## 2. C4 Model

Do **Simon Brown** đề xuất. Mô tả kiến trúc bằng **4 mức phóng to**, như bản đồ: quốc gia → thành phố → con phố → ngôi nhà.

| Mức | Tên | Hiển thị | Người đọc |
|-----|-----|----------|-----------|
| **1** | **System Context** | Hệ thống là **một hộp**, người dùng và hệ thống bên ngoài xung quanh | Mọi người, kể cả không kỹ thuật |
| **2** | **Container** | Các **ứng dụng / kho dữ liệu chạy riêng** bên trong hệ thống (web app, API, DB, queue) + công nghệ | Dev, kiến trúc sư, vận hành |
| **3** | **Component** | Các **thành phần bên trong một container** (module, service, controller) | Dev |
| **4** | **Code** (Classes) | Sơ đồ class / ER chi tiết | Dev (thường **sinh tự động**, ít vẽ tay) |

> **"Container" trong C4 KHÔNG phải Docker container.** Đó là bất cứ thứ gì **chạy riêng hoặc lưu dữ liệu riêng**: web app, mobile app, API, database, message queue. Rất hay bị hỏi.

**Các phần tử:** Person (người dùng), Software System, Container, Component, Relationship (mũi tên có **nhãn mô tả** + **công nghệ/giao thức**).

### Level 1: System Context

```mermaid
C4Context
    title System Context: Shop Online

    Person(customer, "Khách hàng", "Mua hàng online")
    Person(admin, "Quản trị viên", "Quản lý sản phẩm, đơn hàng")

    System(shop, "Shop Online", "Cho phép xem sản phẩm, đặt hàng, thanh toán")

    System_Ext(payment, "Cổng thanh toán", "VNPay / Momo")
    System_Ext(email, "Email Service", "SendGrid")
    System_Ext(shipping, "Đơn vị vận chuyển", "GHN API")

    Rel(customer, shop, "Xem, đặt hàng")
    Rel(admin, shop, "Quản lý")
    Rel(shop, payment, "Thanh toán", "HTTPS")
    Rel(shop, email, "Gửi email", "HTTPS")
    Rel(shop, shipping, "Tạo vận đơn", "HTTPS")
```

**Vẽ tay:** người = hình người (hoặc hộp có biểu tượng người); hệ thống của mình = hộp **màu đậm**; hệ thống ngoài = hộp **màu xám**; mũi tên luôn có nhãn.

### Level 2: Container

```mermaid
C4Container
    title Container: Shop Online

    Person(customer, "Khách hàng")

    System_Boundary(shop, "Shop Online") {
        Container(spa, "Web App", "React, TypeScript", "Giao diện mua hàng")
        Container(mobile, "Mobile App", "Flutter", "Ứng dụng di động")
        Container(api, "Backend API", "ASP.NET Core", "Modular Monolith: Orders, Catalog, Payments")
        ContainerDb(db, "Database", "SQL Server", "Schema riêng cho từng module")
        ContainerQueue(queue, "Message Queue", "RabbitMQ", "Sự kiện bất đồng bộ")
    }

    System_Ext(payment, "Cổng thanh toán")

    Rel(customer, spa, "Dùng", "HTTPS")
    Rel(customer, mobile, "Dùng")
    Rel(spa, api, "Gọi API", "JSON/HTTPS")
    Rel(mobile, api, "Gọi API", "JSON/HTTPS")
    Rel(api, db, "Đọc/ghi", "EF Core")
    Rel(api, queue, "Phát/nhận sự kiện")
    Rel(api, payment, "Thanh toán", "HTTPS")
```

### Level 3: Component (bên trong Backend API)

```mermaid
C4Component
    title Component: Backend API

    Container(spa, "Web App", "React")
    ContainerDb(db, "Database", "SQL Server")

    Container_Boundary(api, "Backend API") {
        Component(orders, "Orders Module", "Clean Architecture", "Tạo, theo dõi đơn hàng")
        Component(catalog, "Catalog Module", "N-tier", "Sản phẩm, danh mục, giá")
        Component(payments, "Payments Module", "", "Xử lý thanh toán")
        Component(auth, "Auth", "ASP.NET Identity + JWT", "Xác thực")
    }

    Rel(spa, orders, "POST /orders", "JSON")
    Rel(spa, catalog, "GET /products", "JSON")
    Rel(orders, catalog, "Lấy giá", "ICatalogApi")
    Rel(orders, payments, "OrderPlaced", "event")
    Rel(orders, db, "orders.*")
    Rel(catalog, db, "catalog.*")
```

### Level 4: Code

Dùng **class diagram** (UML) hoặc **ER diagram** cho một component. Ví dụ class diagram của Orders module:

```mermaid
classDiagram
    class Order {
        +int Id
        +OrderStatus Status
        +AddItem(productId, qty, price)
        +Pay()
        +Cancel()
        +decimal Total
    }
    class OrderItem {
        +int ProductId
        +int Quantity
        +decimal Price
    }
    class IOrderRepository {
        <<interface>>
        +AddAsync(Order)
        +GetAsync(int id) Order
    }
    class PlaceOrderHandler {
        +Handle(PlaceOrderCommand) int
    }
    Order "1" *-- "1..*" OrderItem
    PlaceOrderHandler --> IOrderRepository
    PlaceOrderHandler ..> Order : tạo
```

**Ký hiệu class diagram cần nhớ khi vẽ tay:**

| Ký hiệu | Ý nghĩa |
|---------|---------|
| `+` / `-` / `#` | public / private / protected |
| Mũi tên **nét liền, đầu tam giác rỗng** | Kế thừa (inheritance) |
| Mũi tên **nét đứt, đầu tam giác rỗng** | Implement interface |
| **Hình thoi đặc** | Composition (con chết theo cha: Order – OrderItem) |
| **Hình thoi rỗng** | Aggregation (con sống độc lập) |
| Mũi tên **nét liền** | Association (dùng, giữ tham chiếu) |
| Mũi tên **nét đứt** | Dependency (dùng tạm thời) |

---

## 3. Sequence Diagram

**Mục đích:** Mô tả **thứ tự tương tác** giữa các thành phần trong **một kịch bản cụ thể** theo **thời gian** (trên xuống dưới).

**Ký hiệu:**

| Ký hiệu | Ý nghĩa |
|---------|---------|
| **Participant / Actor** | Hộp (hoặc hình người) trên cùng |
| **Lifeline** | Đường nét đứt dọc từ participant xuống |
| **Activation bar** | Hình chữ nhật hẹp trên lifeline: đang xử lý |
| Mũi tên **nét liền, đầu đặc** | Gọi đồng bộ (chờ kết quả) |
| Mũi tên **nét liền, đầu hở** | Gửi bất đồng bộ (không chờ) |
| Mũi tên **nét đứt** | Trả về (return) |
| Khung `alt` / `else` | Rẽ nhánh if/else |
| Khung `opt` | Tùy chọn (chỉ if) |
| Khung `loop` | Vòng lặp |
| Khung `par` | Song song |

### Ví dụ: Luồng đặt hàng và thanh toán

```mermaid
sequenceDiagram
    autonumber
    actor C as Khách hàng
    participant FE as Web App
    participant API as Orders API
    participant CAT as Catalog
    participant DB as Database
    participant PAY as Cổng thanh toán
    participant Q as Message Queue

    C->>FE: Bấm "Đặt hàng"
    FE->>API: POST /orders {items}
    activate API
    API->>CAT: GetPrice(productIds)
    CAT-->>API: Bảng giá
    API->>DB: INSERT Order (Pending)
    DB-->>API: OrderId = 101
    API->>PAY: Tạo phiên thanh toán (101, 250.000đ)
    PAY-->>API: paymentUrl
    API-->>FE: 201 Created {orderId, paymentUrl}
    deactivate API
    FE-->>C: Chuyển sang trang thanh toán

    C->>PAY: Nhập thông tin, xác nhận
    PAY->>API: Callback (101, kết quả)
    activate API
    alt Thanh toán thành công
        API->>DB: UPDATE Order → Paid
        API-)Q: Phát OrderPaid
    else Thất bại
        API->>DB: UPDATE Order → PaymentFailed
    end
    API-->>PAY: 200 OK
    deactivate API
```

**Mẹo khi vẽ tay:**
- Sắp participant **từ trái sang phải theo thứ tự xuất hiện**: người dùng → FE → BE → DB → hệ thống ngoài.
- **Đánh số** các bước.
- Ghi tên hàm / HTTP method lên mũi tên.
- Chỉ vẽ **một kịch bản** mỗi sơ đồ; nhánh lỗi dùng `alt`.

---

## 4. ER Diagram

**Mục đích:** Mô tả **thực thể** (bảng), **thuộc tính** (cột) và **quan hệ** giữa chúng. Liên hệ [04 · Database Design](../04-database-design/).

### Ký hiệu Crow's Foot (chân chim): phổ biến nhất

| Ký hiệu ở đầu đường nối | Ý nghĩa |
|--------------------------|---------|
| `\|\|` (hai gạch) | Đúng một (bắt buộc) |
| `o\|` (vòng + gạch) | Không hoặc một |
| `\|{` (gạch + chân chim) | Một hoặc nhiều |
| `o{` (vòng + chân chim) | Không hoặc nhiều |

Đọc: **vòng tròn** = có thể không có (tối thiểu 0); **gạch** = ít nhất một; **chân chim** = nhiều.

### Ví dụ: Shop Online

```mermaid
erDiagram
    CUSTOMER ||--o{ ORDER : "đặt"
    ORDER ||--|{ ORDER_ITEM : "gồm"
    PRODUCT ||--o{ ORDER_ITEM : "xuất hiện trong"
    CATEGORY ||--o{ PRODUCT : "chứa"
    ORDER ||--o| PAYMENT : "được thanh toán bởi"

    CUSTOMER {
        int Id PK
        string Name
        string Email UK
        string Phone
    }
    ORDER {
        int Id PK
        int CustomerId FK
        datetime CreatedAt
        string Status
        decimal TotalAmount
    }
    ORDER_ITEM {
        int OrderId PK, FK
        int ProductId PK, FK
        int Quantity
        decimal UnitPrice
    }
    PRODUCT {
        int Id PK
        int CategoryId FK
        string Name
        decimal Price
        int Stock
    }
    CATEGORY {
        int Id PK
        string Name
    }
    PAYMENT {
        int Id PK
        int OrderId FK
        string Method
        string Status
        datetime PaidAt
    }
```

**Đọc quan hệ:** *Một khách hàng đặt **không hoặc nhiều** đơn hàng; một đơn hàng thuộc **đúng một** khách hàng.*

**Ba mức của mô hình dữ liệu:**

| Mức | Nội dung |
|-----|----------|
| **Conceptual** | Chỉ thực thể và quan hệ (cho người nghiệp vụ) |
| **Logical** | Thêm thuộc tính, khóa, đã chuẩn hóa |
| **Physical** | Kiểu dữ liệu cụ thể, index, ràng buộc theo DBMS |

---

## 5. Component Diagram: Frontend & Backend

**Mục đích:** Hiển thị **các thành phần** bên trong một ứng dụng và **phụ thuộc** giữa chúng. Tương ứng với **C4 Level 3**. Tách riêng cho **Frontend** và **Backend**.

### Backend

```mermaid
flowchart TB
    subgraph API["Backend API (ASP.NET Core)"]
        direction TB
        GW["API Layer<br/>Controllers, Middleware, Auth"]
        subgraph Modules
            ORD["Orders Module"]
            CAT["Catalog Module"]
            PAY["Payments Module"]
        end
        SH["Shared<br/>Event Bus, Logging"]
        GW --> ORD & CAT & PAY
        ORD -- ICatalogApi --> CAT
        ORD -. OrderPlaced event .-> PAY
        ORD & CAT & PAY --> SH
    end
    ORD --> DB1[("orders schema")]
    CAT --> DB2[("catalog schema")]
    PAY --> DB3[("payments schema")]
    PAY --> EXT["Cổng thanh toán"]
```

| Component | Trách nhiệm | Interface cung cấp |
|-----------|-------------|--------------------|
| API Layer | Routing, xác thực JWT, xử lý lỗi chung | REST endpoints |
| Orders | Tạo / hủy / theo dõi đơn | `/orders`, event `OrderPlaced` |
| Catalog | Sản phẩm, giá, tồn kho | `/products`, `ICatalogApi` |
| Payments | Thanh toán, hoàn tiền | Lắng nghe `OrderPlaced`, callback |

### Frontend

```mermaid
flowchart TB
    subgraph FE["Web App (React)"]
        direction TB
        R["Router"]
        subgraph Pages
            P1["ProductListPage"]
            P2["CartPage"]
            P3["CheckoutPage"]
        end
        subgraph UI["UI Components dùng chung"]
            C1["ProductCard"]
            C2["Button, Modal, Form"]
        end
        ST["State Management<br/>Cart store, Auth store"]
        SV["API Client<br/>sinh từ OpenAPI"]
        R --> P1 & P2 & P3
        P1 --> C1
        P1 & P2 & P3 --> C2
        P1 & P2 & P3 --> ST
        ST --> SV
    end
    SV -->|HTTPS/JSON| BE["Backend API"]
```

| Component | Trách nhiệm |
|-----------|-------------|
| Router | Điều hướng URL → trang |
| Pages | Màn hình, ghép các component |
| UI Components | Thành phần giao diện tái sử dụng, **không chứa logic nghiệp vụ** |
| State Management | Trạng thái dùng chung (giỏ hàng, người dùng đăng nhập) |
| API Client | Gọi backend; có thể **sinh tự động từ OpenAPI** (liên hệ [phần 05](../05-api-documentation/)) |

---

## 6. State Diagram

**Mục đích:** Mô tả **vòng đời** của **một đối tượng**: các **trạng thái** nó có thể ở và **sự kiện** làm nó chuyển trạng thái.

**Ký hiệu:**

| Ký hiệu | Ý nghĩa |
|---------|---------|
| Chấm tròn đặc | Trạng thái bắt đầu |
| Chấm tròn đặc có viền | Trạng thái kết thúc |
| Hình chữ nhật bo góc | Trạng thái |
| Mũi tên có nhãn | Chuyển trạng thái: `sự kiện [điều kiện] / hành động` |

### Ví dụ: Vòng đời đơn hàng

```mermaid
stateDiagram-v2
    [*] --> Pending : Tạo đơn

    Pending --> Paid : Thanh toán thành công
    Pending --> PaymentFailed : Thanh toán thất bại
    Pending --> Cancelled : Khách hủy / hết 15 phút

    PaymentFailed --> Pending : Thử lại
    PaymentFailed --> Cancelled : Hủy

    Paid --> Shipping : Bàn giao vận chuyển
    Paid --> Refunded : Khách hủy [chưa giao] / hoàn tiền

    Shipping --> Delivered : Giao thành công
    Shipping --> Returned : Giao thất bại

    Delivered --> [*]
    Cancelled --> [*]
    Refunded --> [*]
    Returned --> Refunded : Nhận lại hàng / hoàn tiền
```

**Từ sơ đồ ra code**: sơ đồ trạng thái giúp viết đúng các quy tắc trong entity:

```csharp
public void Cancel()
{
    if (Status is not (OrderStatus.Pending or OrderStatus.PaymentFailed))
        throw new DomainException($"Không thể hủy đơn ở trạng thái {Status}");
    Status = OrderStatus.Cancelled;
}
```

Mỗi mũi tên trong sơ đồ → một test case; mỗi cặp trạng thái **không có** mũi tên → một test "phải ném lỗi". (Trạng thái phức tạp có thể dùng **State pattern**.)

---

## 7. Chọn sơ đồ nào?

| Cần giải thích | Dùng |
|----------------|------|
| Hệ thống làm gì, ai dùng, kết nối với ai | C4 Level 1 Context |
| Gồm những ứng dụng nào, công nghệ gì, giao tiếp ra sao | C4 Level 2 Container |
| Bên trong backend / frontend chia thế nào | C4 Level 3 / Component diagram |
| Cấu trúc class của một module | Class diagram (C4 Level 4) |
| Cấu trúc dữ liệu | ER diagram |
| Một luồng nghiệp vụ chạy qua các thành phần thế nào | Sequence diagram |
| Một đối tượng có những trạng thái nào | State diagram |

---

## 8. Câu hỏi tự luận thường gặp

<details><summary><b>Câu 1.</b> Trình bày C4 model. Vẽ sơ đồ Context và Container cho hệ thống X.</summary>

Bảng 4 mức (tên, hiển thị gì, cho ai) → lưu ý "container ≠ Docker" → vẽ Level 1 (người dùng, hệ thống, hệ thống ngoài) → vẽ Level 2 (web, API, DB, queue, ghi công nghệ trên từng hộp và giao thức trên mũi tên).
</details>

<details><summary><b>Câu 2.</b> Vẽ sequence diagram cho chức năng đăng nhập / đặt hàng.</summary>

Liệt kê participant trái → phải; đánh số bước; phân biệt gọi đồng bộ / trả về / bất đồng bộ; dùng `alt` cho nhánh thành công / thất bại.
</details>

<details><summary><b>Câu 3.</b> Vẽ ER diagram và giải thích các quan hệ.</summary>

Vẽ thực thể với PK/FK → nối bằng ký hiệu chân chim → **đọc thành câu** từng quan hệ → chỉ ra bảng trung gian cho quan hệ N–N.
</details>

<details><summary><b>Câu 4.</b> Vẽ state diagram cho đối tượng X (đơn hàng, vé, tài khoản).</summary>

Liệt kê trạng thái → trạng thái đầu / cuối → nối bằng mũi tên có sự kiện và điều kiện → kiểm tra mọi trạng thái đều có đường tới trạng thái kết thúc (hoặc giải thích vì sao không).
</details>

<details><summary><b>Câu 5.</b> Phân biệt sơ đồ tĩnh và sơ đồ động. Khi nào dùng sơ đồ nào?</summary>

Tĩnh (cấu trúc): C4, component, class, ER. Động (hành vi): sequence, state. Dẫn bảng ở mục 7.
</details>

---

## 9. Bài luyện viết tay

Cho hệ thống **đặt vé xem phim online** (khách xem lịch chiếu, chọn ghế, thanh toán, nhận vé qua email; rạp quản lý phim và suất chiếu):

1. Vẽ **C4 Context** và **C4 Container**.
2. Vẽ **ER diagram**: Movie, Showtime, Room, Seat, Booking, Customer. Ghi rõ ký hiệu quan hệ.
3. Vẽ **sequence diagram** cho luồng "chọn ghế → giữ ghế 10 phút → thanh toán → nhận vé", có nhánh hết thời gian giữ ghế.
4. Vẽ **state diagram** cho **Ghế trong một suất chiếu**: Trống → Đang giữ → Đã bán, và các chuyển trạng thái ngược lại.
5. Vẽ **component diagram** cho backend nếu dùng Modular Monolith.

[← Về trang chủ](../README.md)
