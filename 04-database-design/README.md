# Database Design

## Khái niệm nền
- Primary Key (PK): xác định duy nhất một dòng. Composite Key: khóa gồm nhiều cột `(OrderId, ProductId)`.
- Candidate Key: tập cột tối thiểu có thể làm khóa (chọn một làm PK).
- Foreign Key (FK): tham chiếu PK bảng khác. Quan hệ: 1–1 (FK + UNIQUE), 1–N (FK ở bảng nhiều), N–N (bảng trung gian).
- Functional Dependency (`A → B`): biết A xác định duy nhất B. Partial: phụ thuộc một phần khóa ghép. Transitive: `A → B → C` (cột không khóa phụ thuộc cột không khóa khác).

## Chuẩn hóa (Normalization)
**Chuẩn hóa**: tổ chức dữ liệu thành các bảng để loại bỏ dư thừa và tránh bất thường (anomaly) khi ghi.
- Update anomaly: sửa thông tin (vd. số điện thoại khách) ở nhiều dòng, sót một dòng gây mâu thuẫn.
- Insert anomaly: không thêm được khách mới khi chưa có đơn.
- Delete anomaly: xóa đơn duy nhất làm mất luôn thông tin khách.

Ví dụ bảng gốc: `Orders(OrderId, OrderDate, CustomerName, CustomerPhone, Products)` với `Products = "Bút (2), Vở (5)"`.
- **1NF**: mỗi ô giá trị nguyên tử, không nhóm cột lặp (`Product1`, `Product2`), có khóa chính. Tách mỗi sản phẩm thành một dòng, PK = `(OrderId, ProductId)`.
- **2NF**: đạt 1NF và không có phụ thuộc bộ phận (chỉ xét khi PK là khóa ghép). Tách `Orders(OrderId, OrderDate, CustomerName, CustomerPhone)`, `Products(ProductId, ProductName, UnitPrice)`, `OrderItems(OrderId, ProductId, Quantity)`.
- **3NF**: đạt 2NF và không có phụ thuộc bắc cầu (trong `Orders`: `OrderId → CustomerPhone → CustomerName`). Tách `Customers(CustomerId, CustomerName, CustomerPhone)`, `Orders(OrderId, OrderDate, CustomerId)`.
- **BCNF**: với mọi `X → Y`, X phải là siêu khóa. Vd. `Teaching(Student, Subject, Teacher)` có `Teacher → Subject` nhưng `Teacher` không là khóa; tách `TeacherSubject(Teacher, Subject)` và `StudentTeacher(Student, Teacher)`.

Câu nhớ: mọi cột không khóa phụ thuộc vào khóa (1NF), toàn bộ khóa (2NF), chỉ duy nhất khóa (3NF).
Dễ nhầm: `OrderItems` vẫn lưu `UnitPrice` để giữ giá tại thời điểm mua (dữ liệu lịch sử, không phải dư thừa).

```mermaid
erDiagram
    CUSTOMERS ||--o{ ORDERS : "đặt"
    ORDERS ||--|{ ORDER_ITEMS : "gồm"
    PRODUCTS ||--o{ ORDER_ITEMS : "trong"
    CUSTOMERS { int CustomerId PK
        string CustomerName
        string CustomerPhone }
    ORDERS { int OrderId PK
        date OrderDate
        int CustomerId FK }
    ORDER_ITEMS { int OrderId PK, FK
        int ProductId PK, FK
        int Quantity
        decimal UnitPrice }
    PRODUCTS { int ProductId PK
        string ProductName
        decimal UnitPrice }
```

| Ưu (chuẩn hóa) | Nhược |
| --- | --- |
| Ít dư thừa, không anomaly, ghi nhanh | Nhiều JOIN khi đọc, truy vấn báo cáo phức tạp |

## Phi chuẩn hóa (Denormalization)
**Phi chuẩn hóa**: cố ý thêm dư thừa vào database đã chuẩn hóa để tăng tốc đọc (đánh đổi chi phí ghi và rủi ro lệch dữ liệu). Phải chuẩn hóa trước rồi mới phi chuẩn hóa chỗ thật sự chậm.
- Kỹ thuật: cột tính sẵn (`Orders.TotalAmount`), sao chép cột (`CustomerName` trong `Orders`), cột đếm (`ReviewCount`), bảng tổng hợp (`DailySales`), gộp bảng 1–1, materialized/indexed view.
- Giữ nhất quán: cập nhật cùng transaction, trigger, job định kỳ (chấp nhận trễ), hoặc event (`OrderPlaced`).
- Nên dùng khi đọc nhiều hơn ghi rõ rệt và đã đo thấy JOIN chậm; tránh khi dữ liệu đổi liên tục hoặc thiếu cơ chế đồng bộ.

| Tiêu chí | Normalization | Denormalization |
| --- | --- | --- |
| Mục tiêu | Toàn vẹn dữ liệu | Hiệu năng đọc |
| Dư thừa | Tối thiểu | Có chủ đích |
| Đọc / Ghi | Chậm hơn (JOIN) / Nhanh | Nhanh hơn / Chậm hơn (sửa nhiều chỗ) |
| Phù hợp | OLTP | OLAP, báo cáo |

## OLTP vs OLAP
Dữ liệu chuyển từ OLTP sang OLAP qua ETL (Extract → Transform → Load) hoặc ELT.

| Tiêu chí | OLTP | OLAP |
| --- | --- | --- |
| Mục đích | Vận hành hằng ngày (đặt hàng, thanh toán) | Phân tích, báo cáo |
| Thao tác | Nhiều giao dịch nhỏ, INSERT/UPDATE | Ít truy vấn, quét rất nhiều dòng |
| Thiết kế | Chuẩn hóa (3NF) | Phi chuẩn hóa (Star/Snowflake) |
| Dữ liệu | Hiện tại | Lịch sử nhiều năm |
| Hệ thống | SQL Server, PostgreSQL, MySQL | BigQuery, Snowflake, Synapse |

## Fact & Dimension tables
Trong Data Warehouse (Dimensional Modeling của Ralph Kimball). **Grain**: ý nghĩa của một dòng trong fact table (vd. một sản phẩm trong một đơn hàng), cần xác định đầu tiên.

| Tiêu chí | Fact table | Dimension table |
| --- | --- | --- |
| Chứa | Số đo (measures): `Quantity`, `Revenue`, `Discount` | Ngữ cảnh: ai, cái gì, ở đâu, khi nào (`Category`, `City`, `Month`) |
| Số dòng / Thay đổi | Rất nhiều / Chỉ thêm mới | Ít hơn / Ít thay đổi |
| Khóa | FK tới các dimension | Surrogate key (số tự tăng) |
| Câu hỏi | "Bao nhiêu?" | "Theo cái gì?" |

```mermaid
erDiagram
    FACT_SALES }o--|| DIM_DATE : ""
    FACT_SALES }o--|| DIM_PRODUCT : ""
    FACT_SALES }o--|| DIM_CUSTOMER : ""
    FACT_SALES }o--|| DIM_STORE : ""
    FACT_SALES { int DateKey FK
        int ProductKey FK
        int CustomerKey FK
        int StoreKey FK
        int Quantity
        decimal Revenue }
    DIM_DATE { int DateKey PK
        int Month
        int Quarter
        int Year }
    DIM_PRODUCT { int ProductKey PK
        string ProductName
        string Category }
    DIM_CUSTOMER { int CustomerKey PK
        string CustomerName
        string City }
    DIM_STORE { int StoreKey PK
        string StoreName
        string Region }
```

**Star schema**: dimension phẳng (mặc định). **Snowflake schema**: chuẩn hóa tiếp dimension (`DimProduct → DimCategory`).

| Tiêu chí | Star | Snowflake |
| --- | --- | --- |
| JOIN / Tốc độ đọc | Ít / Nhanh hơn | Nhiều / Chậm hơn |
| Dung lượng / Độ dễ hiểu | Dư thừa hơn / Dễ | Tiết kiệm hơn / Phức tạp hơn |

- Measure: Additive (cộng mọi chiều: doanh thu), Semi-additive (không cộng theo thời gian: tồn kho, số dư), Non-additive (tỷ lệ %, đơn giá).
- Loại fact: Transaction (mỗi giao dịch), Periodic Snapshot (tồn kho cuối ngày), Accumulating Snapshot (các mốc của một đơn).
- SCD (Slowly Changing Dimension): Type 1 (ghi đè, mất lịch sử), Type 2 (thêm dòng mới có `ValidFrom`, `ValidTo`, `IsCurrent` — phổ biến nhất), Type 3 (thêm cột `PreviousCity`).

## Câu hỏi hay ra
1. Trình bày 1NF, 2NF, 3NF kèm ví dụ.
   - Nêu 3 loại anomaly, đưa một bảng chưa chuẩn hóa qua từng bước (quy tắc, vi phạm, tách bảng), vẽ ER cuối.
2. Khi nào denormalize và giữ dữ liệu nhất quán bằng cách nào?
   - Nêu điều kiện (đọc nhiều hơn ghi, đã đo JOIN chậm), 2–3 kỹ thuật, cách đồng bộ (transaction, trigger, job, event).
3. Phân biệt fact, dimension và vẽ star schema.
   - Kẻ bảng fact vs dimension, xác định grain, vẽ 1 fact + 3–4 dim, phân biệt additive/semi/non-additive.
4. So sánh OLTP vs OLAP và Star vs Snowflake.
   - OLTP ghi nhiều nên chuẩn hóa; OLAP quét lớn nên phi chuẩn hóa (ETL nối giữa). Star ít JOIN làm mặc định, Snowflake khi dimension rất lớn.

## Bài tập
1. Chuẩn hóa bảng `Student(StudentId, StudentName, ClassId, ClassName, TeacherName, Courses)` (cột `Courses` dạng `"Toán: 8, Văn: 7"`) lên 3NF và vẽ ER.
2. Thiết kế star schema cho đặt phòng khách sạn (grain, fact table, 4 dimension, phân loại measure).
3. Đề xuất 2 điểm denormalize cho bài 1 nếu màn hình bảng điểm lớp chậm và cách giữ nhất quán.
