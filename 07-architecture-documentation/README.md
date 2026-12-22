# Architecture Documentation

Mỗi sơ đồ trả lời một câu hỏi cho một nhóm người đọc; lý do chọn thiết kế ghi trong ADR (Architecture Decision Record).
Sơ đồ tĩnh (cấu trúc): C4, Component, Class, ER. Sơ đồ động (hành vi): Sequence, State.

## C4 Model
Do Simon Brown đề xuất, mô tả kiến trúc qua 4 mức phóng to (ví dụ hệ thống Shop Online).
Dễ nhầm: "Container" trong C4 không phải Docker container, mà là mọi ứng dụng hoặc kho dữ liệu chạy riêng (web app, API, DB, queue).

| Mức | Tên | Hiển thị | Người đọc |
| --- | --- | --- | --- |
| 1 | System Context | Hệ thống là 1 hộp, người dùng và hệ thống ngoài | Mọi người |
| 2 | Container | Ứng dụng, DB, queue chạy riêng + công nghệ | Dev, kiến trúc sư, ops |
| 3 | Component | Module/service bên trong một container | Dev |
| 4 | Code | Sơ đồ class/ER chi tiết (thường sinh tự động) | Dev |

```mermaid
C4Context
    Person(customer, "Khách hàng")
    System(shop, "Shop Online", "Xem, đặt hàng, thanh toán")
    System_Ext(payment, "Cổng thanh toán", "VNPay / Momo")
    System_Ext(email, "Email", "SendGrid")
    Rel(customer, shop, "Dùng")
    Rel(shop, payment, "Thanh toán", "HTTPS")
    Rel(shop, email, "Gửi email", "HTTPS")
```

```mermaid
C4Container
    Person(customer, "Khách hàng")
    System_Boundary(shop, "Shop Online") {
        Container(spa, "Web App", "React")
        Container(api, "Backend API", "ASP.NET Core", "Orders, Catalog, Payments")
        ContainerDb(db, "Database", "SQL Server", "Schema theo module")
        ContainerQueue(queue, "Queue", "RabbitMQ")
    }
    System_Ext(payment, "Cổng thanh toán")
    Rel(customer, spa, "HTTPS")
    Rel(spa, api, "JSON/HTTPS")
    Rel(api, db, "EF Core")
    Rel(api, queue, "Event")
    Rel(api, payment, "HTTPS")
```

Level 3 (Component) phóng to vào một container (vd. Orders, Catalog, Payments, Auth trong Backend API). Level 4 dùng class diagram (nét liền tam giác rỗng = kế thừa, nét đứt tam giác rỗng = implement, hình thoi đặc = composition, hình thoi rỗng = aggregation, nét liền = association, nét đứt = dependency; `+`/`-`/`#` = public/private/protected).

## Sequence Diagram
Mô tả thứ tự tương tác giữa các thành phần trong một kịch bản theo thời gian (trên xuống dưới).
Ký hiệu: participant/actor (trái sang phải: user → FE → BE → DB → ngoài), lifeline (nét đứt dọc), activation bar, nét liền đầu đặc (gọi đồng bộ), nét liền đầu hở (bất đồng bộ), nét đứt (trả về); khung `alt`/`else`, `opt`, `loop`, `par`.

```mermaid
sequenceDiagram
    autonumber
    actor C as Khách hàng
    participant FE as Web App
    participant API as Orders API
    participant DB as Database
    participant PAY as Cổng thanh toán
    participant Q as Queue
    C->>FE: Đặt hàng
    FE->>API: POST /orders
    API->>DB: INSERT Order (Pending)
    API->>PAY: Tạo thanh toán
    PAY-->>API: paymentUrl
    API-->>FE: 201 Created
    PAY->>API: Callback (kết quả)
    alt Thành công
        API->>DB: UPDATE → Paid
        API-)Q: Phát OrderPaid
    else Thất bại
        API->>DB: UPDATE → PaymentFailed
    end
    API-->>PAY: 200 OK
```

## ER Diagram
Mô tả thực thể (bảng), thuộc tính (cột) và quan hệ. Ba mức: Conceptual (thực thể, quan hệ), Logical (thêm cột, khóa, chuẩn hóa), Physical (kiểu dữ liệu, index theo DBMS).
Ký hiệu Crow's Foot: `||` đúng một, `o|` không hoặc một, `|{` một hoặc nhiều, `o{` không hoặc nhiều (vòng = tối thiểu 0, gạch = tối thiểu 1, chân chim = nhiều).

```mermaid
erDiagram
    CUSTOMER ||--o{ ORDER : "đặt"
    ORDER ||--|{ ORDER_ITEM : "gồm"
    PRODUCT ||--o{ ORDER_ITEM : "trong"
    ORDER ||--o| PAYMENT : "thanh toán"
    CUSTOMER { int Id PK
        string Name
        string Email UK }
    ORDER { int Id PK
        int CustomerId FK
        string Status }
    ORDER_ITEM { int OrderId PK, FK
        int ProductId PK, FK
        int Quantity
        decimal UnitPrice }
    PRODUCT { int Id PK
        string Name
        decimal Price }
    PAYMENT { int Id PK
        int OrderId FK
        string Status }
```

## Component Diagram (Backend & Frontend)
Tương ứng C4 Level 3, tách riêng cho BE và FE.
- Backend: API Layer (routing, JWT, middleware), các module (`Orders`, `Catalog`, `Payments` kèm schema riêng), Shared (event bus, logging).
- Frontend: Router, Pages, UI Components (tái sử dụng, không chứa logic nghiệp vụ), State Management (cart, auth), API Client (sinh từ OpenAPI).

```mermaid
flowchart TB
    subgraph FE["Web App (React)"]
        R[Router] --> P[Pages] --> UI[UI Components]
        P --> ST[State] --> CL[API Client]
    end
    subgraph BE["Backend API"]
        GW[API Layer] --> ORD[Orders] & CAT[Catalog] & PAY[Payments]
        ORD -- ICatalogApi --> CAT
        ORD -. OrderPlaced .-> PAY
    end
    CL -->|HTTPS/JSON| GW
```

## State Diagram
Mô tả vòng đời của một đối tượng: chấm đặc (bắt đầu), chấm đặc có viền (kết thúc), hộp bo góc (trạng thái), mũi tên có nhãn `sự kiện [điều kiện] / hành động`. Mỗi mũi tên ứng với một test case; cặp không có mũi tên ứng với test báo lỗi.

```mermaid
stateDiagram-v2
    [*] --> Pending : Tạo đơn
    Pending --> Paid : Thanh toán thành công
    Pending --> PaymentFailed : Thất bại
    Pending --> Cancelled : Hủy / hết 15p
    PaymentFailed --> Pending : Thử lại
    PaymentFailed --> Cancelled : Hủy
    Paid --> Shipping : Giao hàng
    Paid --> Refunded : Hủy [chưa giao]
    Shipping --> Delivered : Thành công
    Shipping --> Returned : Thất bại
    Returned --> Refunded : Hoàn tiền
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
| Cấu trúc class một module / cấu trúc dữ liệu | Class diagram / ER diagram |
| Một luồng tương tác / vòng đời một đối tượng | Sequence diagram / State diagram |

## Câu hỏi hay ra
1. Trình bày C4 model và vẽ Context, Container cho hệ thống X.
   - Kẻ bảng 4 mức, nêu rõ container không phải Docker; vẽ hộp, người dùng, hệ thống ngoài, ghi công nghệ và giao thức trên mũi tên.
2. Vẽ sequence diagram cho luồng đăng nhập hoặc đặt hàng.
   - Đặt participant trái sang phải, đánh số bước, phân biệt đồng bộ/bất đồng bộ/trả về, dùng `alt` cho nhánh lỗi.
3. Vẽ ER diagram và giải thích quan hệ.
   - Đủ PK/FK, ký hiệu Crow's Foot, đọc thành câu từng quan hệ, có bảng trung gian cho N–N.
4. Vẽ state diagram và phân biệt sơ đồ tĩnh/động.
   - Tĩnh (C4, Component, Class, ER), động (Sequence, State); kiểm tra trạng thái đầu/cuối và nhãn chuyển trạng thái.

## Bài tập
Với hệ thống đặt vé xem phim online (xem lịch, chọn ghế, thanh toán, nhận vé qua email; rạp quản lý phim và suất chiếu):
1. Vẽ C4 Context, C4 Container và Component diagram cho backend (Modular Monolith).
2. Vẽ ER diagram cho `Movie`, `Showtime`, `Room`, `Seat`, `Booking`, `Customer`.
3. Vẽ sequence diagram (chọn ghế → giữ ghế 10 phút → thanh toán → nhận vé, có nhánh hết hạn) và state diagram cho ghế trong suất chiếu (Trống, Đang giữ, Đã bán).
