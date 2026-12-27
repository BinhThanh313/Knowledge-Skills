# Architecture Documentation

Mỗi sơ đồ trả lời một câu hỏi cho một nhóm người đọc; lý do chọn thiết kế ghi trong ADR (Architecture Decision Record) gồm 4 mục: Title, Context, Decision, Consequences.
Sơ đồ tĩnh (cấu trúc): C4, Component, Class, ER. Sơ đồ động (hành vi): Sequence, State.

## C4 Model
Do Simon Brown đề xuất, mô tả kiến trúc qua 4 mức phóng to (ví dụ hệ thống Shop Online).
Dễ nhầm: "Container" trong C4 không phải Docker container, mà là mọi ứng dụng hoặc kho dữ liệu chạy riêng (web app, API, DB, queue).
Quy tắc vẽ tay: mỗi hộp ghi đủ Tên, Loại phần tử (`[Person]`, `[Software System]`, `[Container: công nghệ]`, `[Component]`) và Mô tả ngắn, kèm Chú giải (Legend) ở góc hình; mũi tên ghi rõ hành động và giao thức.

| Mức | Tên | Hiển thị | Người đọc |
| --- | --- | --- | --- |
| 1 | System Context | Hệ thống là 1 hộp, người dùng và hệ thống ngoài | Mọi người |
| 2 | Container | Ứng dụng, DB, queue chạy riêng + công nghệ | Dev, kiến trúc sư, ops |
| 3 | Component | Module/service bên trong một container | Dev |
| 4 | Code (Classes) | Sơ đồ class/ER chi tiết (thường sinh tự động) | Dev |

### Level 1: Context

```mermaid
C4Context
    Person(customer, "Khách hàng", "Mua hàng online")
    System(shop, "Shop Online", "Xem, đặt hàng, thanh toán")
    System_Ext(payment, "Cổng thanh toán", "VNPay / Momo")
    System_Ext(email, "Email", "SendGrid")
    Rel(customer, shop, "Xem, đặt hàng", "HTTPS")
    Rel(shop, payment, "Thanh toán", "HTTPS")
    Rel(shop, email, "Gửi email", "HTTPS")
```

### Level 2: Containers

```mermaid
flowchart TB
    customer(["<b>Khách hàng</b><br/>[Person]"])
    subgraph shop["Shop Online [Software System]"]
        spa["<b>Web App</b><br/>[Container: React]<br/>Giao diện mua hàng"]
        api["<b>Backend API</b><br/>[Container: ASP.NET Core]<br/>Orders, Catalog, Payments"]
        db[("<b>Database</b><br/>[Container: SQL Server]<br/>Schema theo module")]
        queue[["<b>Queue</b><br/>[Container: RabbitMQ]<br/>Sự kiện bất đồng bộ"]]
    end
    payment["<b>Cổng thanh toán</b><br/>[Software System]<br/>VNPay / Momo"]
    email["<b>Email</b><br/>[Software System]<br/>SendGrid"]
    customer -->|"Dùng<br/>[HTTPS]"| spa
    spa -->|"Gọi API<br/>[JSON/HTTPS]"| api
    api -->|"Đọc/ghi<br/>[EF Core / SQL]"| db
    api -->|"Phát/nhận sự kiện<br/>[AMQP]"| queue
    api -->|"Thanh toán<br/>[HTTPS]"| payment
    api -->|"Gửi email<br/>[HTTPS]"| email
```

### Level 3: Components

```mermaid
flowchart TB
    spa["<b>Web App</b><br/>[Container: React]"]
    subgraph api["Backend API [Container: ASP.NET Core]"]
        auth["<b>Auth</b><br/>[Component: ASP.NET Identity + JWT]<br/>Xác thực, phân quyền"]
        orders["<b>Orders Module</b><br/>[Component: Clean Architecture]<br/>Tạo, theo dõi đơn"]
        catalog["<b>Catalog Module</b><br/>[Component: N-tier]<br/>Sản phẩm, giá, tồn kho"]
        payments["<b>Payments Module</b><br/>[Component: Service]<br/>Xử lý thanh toán"]
    end
    db[("<b>Database</b><br/>[Container: SQL Server]")]
    payment["<b>Cổng thanh toán</b><br/>[Software System]<br/>VNPay / Momo"]
    spa -->|"Đăng nhập<br/>[JSON/HTTPS]"| auth
    spa -->|"POST /orders<br/>[JSON/HTTPS]"| orders
    spa -->|"GET /products<br/>[JSON/HTTPS]"| catalog
    orders -->|"Lấy giá<br/>[ICatalogApi]"| catalog
    orders -->|"Tạo phiên thanh toán<br/>[IPaymentsApi]"| payments
    payments -.->|"Báo kết quả<br/>[OrderPaid / PaymentFailed event]"| orders
    auth -->|"Đọc/ghi<br/>[identity.*]"| db
    orders -->|"Đọc/ghi<br/>[orders.*]"| db
    catalog -->|"Đọc/ghi<br/>[catalog.*]"| db
    payments -->|"Đọc/ghi<br/>[payments.*]"| db
    payments -->|"Tạo thanh toán, nhận callback<br/>[HTTPS]"| payment
```

### Level 4: Classes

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

Ký hiệu class diagram: `+`/`-`/`#` = public/private/protected; nét liền tam giác rỗng = kế thừa; nét đứt tam giác rỗng = implement; hình thoi đặc = composition (con chết theo cha); hình thoi rỗng = aggregation (con sống độc lập); nét liền = association; nét đứt = dependency.

### Sơ đồ bổ trợ
Bốn mức trên chỉ mô tả cấu trúc tĩnh của một hệ thống; C4 có thêm 3 sơ đồ cho phần còn thiếu:

| Sơ đồ | Trả lời câu hỏi |
| --- | --- |
| System Landscape | Tổ chức có những hệ thống nào, liên quan nhau ra sao? (Context nhưng không xoay quanh một hệ thống) |
| Dynamic | Các phần tử phối hợp thế nào trong một kịch bản? (đánh số thứ tự mũi tên; vai trò giống Sequence) |
| Deployment | Container chạy trên máy/môi trường nào, bao nhiêu bản? |

Ví dụ Deployment cho môi trường Production: hộp ngoài là nơi chạy (Deployment Node), hộp trong là container đã có ở Level 2. Đây mới là chỗ thể hiện Docker, Kubernetes, máy ảo.

```mermaid
flowchart TB
    subgraph device["Máy khách hàng [Deployment Node: Trình duyệt]"]
        spa["<b>Web App</b><br/>[Container: React]"]
    end
    subgraph prod["Production [Deployment Node: Cloud]"]
        subgraph app["App Server x2 [Deployment Node: Docker]"]
            api["<b>Backend API</b><br/>[Container: ASP.NET Core]"]
        end
        subgraph mq["Message Broker [Deployment Node: Docker]"]
            queue[["<b>Queue</b><br/>[Container: RabbitMQ]"]]
        end
        subgraph dbs["DB Server [Deployment Node: Máy ảo]"]
            db[("<b>Database</b><br/>[Container: SQL Server]")]
        end
    end
    spa -->|"Gọi API<br/>[JSON/HTTPS]"| api
    api -->|"Đọc/ghi<br/>[EF Core / SQL]"| db
    api -->|"Phát/nhận sự kiện<br/>[AMQP]"| queue
```

### Dùng C4 trong thực tế
- Không cần vẽ đủ 4 mức: Context và Container là đủ cho đa số team; Component chỉ vẽ khi thật sự có ích; Code nên để IDE sinh khi cần vì lỗi thời rất nhanh.
- C4 không quy định ký hiệu: hình khối, màu sắc tùy chọn, miễn có Legend và nhất quán giữa các mức.
- Phân biệt Container và Component: Container chạy/triển khai riêng được; Component nằm trong một container và không triển khai riêng.
- Diagrams as code (Structurizr DSL, Mermaid, PlantUML): lưu sơ đồ cùng repo, review qua pull request. Structurizr định nghĩa một model rồi sinh nhiều sơ đồ, nên đổi tên một phần tử thì mọi mức cùng đổi.

Lỗi thường gặp:

| Lỗi | Sửa |
| --- | --- |
| Trộn mức: class nằm cạnh hệ thống ngoài | Mỗi sơ đồ giữ một mức, cần chi tiết thì vẽ sơ đồ mức dưới |
| Mũi tên trống hoặc chỉ ghi "Dùng" | Ghi hành động cụ thể + giao thức: "Tạo thanh toán [HTTPS]" |
| Vẽ thư viện (EF Core, Serilog) thành container | Ghi vào phần công nghệ của container hoặc trên mũi tên |
| Vẽ hệ thống ngoài kèm chi tiết bên trong | Giữ là một hộp `[Software System]` vì mình không sở hữu nó |

## Sequence Diagram
Mô tả thứ tự tương tác giữa các thành phần trong một kịch bản theo thời gian (trên xuống dưới).
Ký hiệu: participant/actor (trái sang phải: user → FE → BE → DB → ngoài), lifeline (nét đứt dọc), activation bar, nét liền đầu đặc (gọi đồng bộ), nét liền đầu hở (bất đồng bộ), nét đứt (trả về); khung `alt`/`else`, `opt`, `loop`, `par`.
Chỉ vẽ mũi tên trả về (`-->>`) khi có dữ liệu đáng kể; callback cổng thanh toán là luồng webhook bất đồng bộ riêng.

```mermaid
sequenceDiagram
    autonumber
    actor C as Khách hàng
    participant FE as Web App
    participant API as Orders API
    participant CAT as Catalog
    participant PM as Payments
    participant DB as Database
    participant PAY as Cổng thanh toán
    participant Q as Queue
    C->>FE: Đặt hàng
    FE->>API: POST /orders
    activate API
    API->>CAT: GetPrice(productIds)
    CAT-->>API: Bảng giá
    API->>DB: INSERT Order (Pending)
    API->>PM: CreatePayment(orderId, amount)
    activate PM
    PM->>DB: INSERT Payment (Pending)
    PM->>PAY: Tạo phiên thanh toán
    PAY-->>PM: paymentUrl
    PM-->>API: paymentUrl
    deactivate PM
    API-->>FE: 201 Created (orderId, paymentUrl)
    deactivate API
    PAY->>PM: Callback (kết quả)
    activate PM
    alt Thành công
        PM->>DB: UPDATE Payment → Succeeded
        PM-)Q: Phát OrderPaid
    else Thất bại
        PM->>DB: UPDATE Payment → Failed
        PM-)Q: Phát PaymentFailed
    end
    PM-->>PAY: 200 OK
    deactivate PM
    Q-)API: OrderPaid hoặc PaymentFailed
    API->>DB: UPDATE Order (Paid hoặc PaymentFailed)
```

## ER Diagram
Mô tả thực thể (bảng), thuộc tính (cột) và quan hệ. Ba mức: Conceptual (thực thể, quan hệ), Logical (thêm cột, khóa, chuẩn hóa), Physical (kiểu dữ liệu, index theo DBMS).
Ký hiệu Crow's Foot: `||` đúng một, `o|` không hoặc một, `|{` một hoặc nhiều, `o{` không hoặc nhiều (vòng = tối thiểu 0, gạch = tối thiểu 1, chân chim = nhiều).
Quan hệ N–N phải tách thành bảng trung gian có khóa chính ghép (`PK, FK`), như `ORDER_ITEM` giữa `ORDER` và `PRODUCT`.

```mermaid
erDiagram
    CUSTOMER ||--o{ ORDER : "đặt"
    ORDER ||--|{ ORDER_ITEM : "gồm"
    PRODUCT ||--o{ ORDER_ITEM : "trong"
    ORDER ||--o{ PAYMENT : "thanh toán"
    CUSTOMER {
        int Id PK
        string Name
        string Email UK
    }
    ORDER {
        int Id PK
        int CustomerId FK
        string Status
    }
    ORDER_ITEM {
        int OrderId PK, FK
        int ProductId PK, FK
        int Quantity
        decimal UnitPrice
    }
    PRODUCT {
        int Id PK
        string Name
        decimal Price
    }
    PAYMENT {
        int Id PK
        int OrderId FK
        string Status
    }
```

## Component Diagram
Tương ứng C4 Level 3, tách riêng cho Backend và Frontend.

### Backend
Gồm API Layer (routing, JWT, middleware), các module nghiệp vụ (`Orders`, `Catalog`, `Payments`) mỗi module một schema DB riêng, và phần Shared (event bus, logging). Orders gọi Payments đồng bộ qua `IPaymentsApi` để lấy paymentUrl; Payments phát event `OrderPaid` hoặc `PaymentFailed` khi có kết quả.

```mermaid
flowchart TB
    subgraph BE["Backend API (ASP.NET Core)"]
        GW["API Layer<br/>Controllers, Auth, Middleware"]
        ORD["Orders Module"]
        CAT["Catalog Module"]
        PAY["Payments Module"]
        SH["Shared<br/>Event Bus, Logging"]
        GW --> ORD & CAT & PAY
        ORD -- ICatalogApi --> CAT
        ORD -- IPaymentsApi --> PAY
        PAY -. "OrderPaid / PaymentFailed event" .-> ORD
        ORD & CAT & PAY --> SH
    end
    ORD --> DB1[("orders schema")]
    CAT --> DB2[("catalog schema")]
    PAY --> DB3[("payments schema")]
    PAY --> EXT["Cổng thanh toán"]
```

### Frontend
Tách tầng Router, Pages (ghép màn hình), UI Components (tái sử dụng, thuần hiển thị, không chứa logic nghiệp vụ), State / Store (giỏ hàng, auth) và API Client (sinh từ OpenAPI, kèm interceptor gắn token và xử lý 401).

```mermaid
flowchart TB
    subgraph FE["Web App (React)"]
        R["Router"]
        P["Pages<br/>ProductList, Cart, Checkout"]
        UI["UI Components<br/>Button, Modal, ProductCard"]
        ST["State / Store<br/>Cart, Auth"]
        CL["API Client<br/>OpenAPI + Interceptor"]
        R --> P
        P --> UI
        P --> ST
        ST --> CL
    end
    CL -->|HTTPS/JSON| BE["Backend API"]
```

## State Diagram
Mô tả vòng đời của một đối tượng: chấm đặc (bắt đầu), chấm đặc có viền (kết thúc), hộp bo góc (trạng thái), mũi tên có nhãn `sự kiện [điều kiện] / hành động`. Mỗi mũi tên ứng với một test case; cặp không có mũi tên ứng với test báo lỗi.
Dễ nhầm: State diagram khác Flowchart — hộp chỉ ghi trạng thái kéo dài (`Pending`, `Paid`), không ghi hành động (`Gửi mail`, `Kiểm tra`); hành động đặt sau dấu `/` trên mũi tên.

```mermaid
stateDiagram-v2
    [*] --> Pending : Tạo đơn
    Pending --> Paid : Thanh toán thành công
    Pending --> PaymentFailed : Thất bại
    Pending --> Cancelled : Hủy hoặc hết 15 phút
    PaymentFailed --> Pending : Thử lại
    PaymentFailed --> Cancelled : Hủy
    Paid --> Shipping : Bàn giao vận chuyển
    Paid --> Refunded : Hủy [chưa giao] / hoàn tiền
    Shipping --> Delivered : Giao thành công
    Shipping --> Returned : Giao thất bại
    Returned --> Refunded : Nhận lại hàng / hoàn tiền
    Delivered --> [*]
    Cancelled --> [*]
    Refunded --> [*]
```

## Chọn sơ đồ nào?

| Cần mô tả | Sơ đồ |
| --- | --- |
| Ai dùng hệ thống, kết nối với hệ thống ngoài nào | C4 Level 1 (Context) |
| Các ứng dụng, DB, queue và công nghệ | C4 Level 2 (Container) |
| Bên trong BE/FE chia thành phần nào | C4 Level 3 / Component |
| Container chạy ở đâu, bao nhiêu bản | C4 Deployment |
| Cấu trúc class một module / cấu trúc dữ liệu | Class diagram / ER diagram |
| Một luồng tương tác / vòng đời một đối tượng | Sequence diagram / State diagram |

## Câu hỏi hay ra
1. Trình bày C4 model và vẽ Context, Container cho hệ thống X.
   - Kẻ bảng 4 mức, nêu rõ container không phải Docker; vẽ hộp đủ tên/loại/công nghệ/mô tả kèm legend, mũi tên có động từ và giao thức.
2. Vẽ sequence diagram cho luồng đăng nhập hoặc đặt hàng.
   - Đặt participant trái sang phải, đánh số bước, có activation bar, phân biệt đồng bộ/bất đồng bộ/trả về, dùng `alt` cho nhánh lỗi.
3. Vẽ ER diagram và giải thích quan hệ.
   - Đủ PK/FK, ký hiệu Crow's Foot, đọc thành câu từng quan hệ, tách bảng trung gian cho N–N.
4. Vẽ state diagram và phân biệt sơ đồ tĩnh/động.
   - Tĩnh (C4, Component, Class, ER), động (Sequence, State); không nhầm state với flowchart, đủ trạng thái đầu/cuối và nhãn mũi tên.
