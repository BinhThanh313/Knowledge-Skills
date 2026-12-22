# 04 · Database Design

> Cheatsheet ôn thi tự luận: **Normalization → Denormalization → Fact & Dimension tables.**
> Dùng xuyên suốt một ví dụ: **cửa hàng bán hàng online**.

## Mục lục

1. [Khái niệm nền](#1-khái-niệm-nền)
2. [Normalization (Chuẩn hóa)](#2-normalization-chuẩn-hóa)
3. [Denormalization (Phi chuẩn hóa)](#3-denormalization-phi-chuẩn-hóa)
4. [OLTP vs OLAP](#4-oltp-vs-olap)
5. [Fact & Dimension tables](#5-fact--dimension-tables)
6. [Câu hỏi tự luận thường gặp](#6-câu-hỏi-tự-luận-thường-gặp)
7. [Bài luyện viết tay](#7-bài-luyện-viết-tay)

---

## 1. Khái niệm nền

| Thuật ngữ | Ý nghĩa |
|-----------|---------|
| **Primary Key (PK)** | Cột (hoặc nhóm cột) xác định **duy nhất** một dòng |
| **Foreign Key (FK)** | Cột tham chiếu tới PK của bảng khác, tạo quan hệ |
| **Composite Key** | Khóa gồm nhiều cột, vd. `(OrderId, ProductId)` |
| **Candidate Key** | Mọi tập cột tối thiểu có thể làm khóa; chọn một làm PK |
| **Functional Dependency** `A → B` | Biết A thì xác định được **duy nhất** B (vd. `ProductId → ProductName`) |
| **Partial Dependency** | Cột phụ thuộc vào **một phần** của khóa ghép |
| **Transitive Dependency** | `A → B → C`: cột không khóa phụ thuộc vào cột không khóa khác |

**Quan hệ giữa các bảng:**

| Quan hệ | Ví dụ | Cách cài đặt |
|---------|-------|--------------|
| 1 – 1 | User – UserProfile | FK + UNIQUE |
| 1 – N | Customer – Orders | FK ở bảng "nhiều" (`Orders.CustomerId`) |
| N – N | Orders – Products | **Bảng trung gian** `OrderItems(OrderId, ProductId, Quantity)` |

---

## 2. Normalization (Chuẩn hóa)

**Định nghĩa:** Quá trình tổ chức dữ liệu thành các bảng để **loại bỏ dư thừa** và **tránh bất thường (anomaly)** khi thêm, sửa, xóa.

### Vì sao cần? Ba loại bất thường

Bảng chưa chuẩn hóa:

| OrderId | OrderDate | CustomerName | CustomerPhone | Products |
|---------|-----------|--------------|---------------|----------|
| 1 | 2026-12-01 | An | 0901 | Bút (2), Vở (5) |
| 2 | 2026-12-02 | An | 0901 | Bút (1) |
| 3 | 2026-12-02 | Bình | 0902 | Thước (3) |

| Bất thường | Ví dụ |
|------------|-------|
| **Update anomaly** (sửa) | An đổi số điện thoại → phải sửa **nhiều dòng**; sót một dòng là dữ liệu mâu thuẫn |
| **Insert anomaly** (thêm) | Không thêm được khách hàng mới **chưa có đơn hàng** |
| **Delete anomaly** (xóa) | Xóa đơn số 3 → **mất luôn** thông tin khách Bình |

### 1NF: Dạng chuẩn 1

**Quy tắc:**
- Mỗi ô chứa **giá trị nguyên tử** (không chứa danh sách, không chứa nhiều giá trị).
- Không có nhóm cột lặp (`Product1`, `Product2`, `Product3`).
- Mỗi dòng xác định duy nhất bằng khóa chính.

**Vi phạm:** cột `Products = "Bút (2), Vở (5)"`.
**Sửa:** tách mỗi sản phẩm thành một dòng, khóa chính là `(OrderId, ProductId)`.

| OrderId | ProductId | OrderDate | CustomerName | CustomerPhone | ProductName | UnitPrice | Quantity |
|---------|-----------|-----------|--------------|---------------|-------------|-----------|----------|
| 1 | P1 | 2026-12-01 | An | 0901 | Bút | 5.000 | 2 |
| 1 | P2 | 2026-12-01 | An | 0901 | Vở | 10.000 | 5 |
| 2 | P1 | 2026-12-02 | An | 0901 | Bút | 5.000 | 1 |

### 2NF: Dạng chuẩn 2

**Quy tắc:** Đạt 1NF **và** không có **phụ thuộc bộ phận**: mọi cột không khóa phải phụ thuộc vào **toàn bộ** khóa chính (chỉ xảy ra khi khóa là khóa ghép).

**Vi phạm (khóa = `OrderId, ProductId`):**
- `OrderId → OrderDate, CustomerName, CustomerPhone` (chỉ phụ thuộc một phần khóa)
- `ProductId → ProductName, UnitPrice` (chỉ phụ thuộc một phần khóa)

**Sửa: tách bảng**

```
Orders(OrderId PK, OrderDate, CustomerName, CustomerPhone)
Products(ProductId PK, ProductName, UnitPrice)
OrderItems(OrderId FK, ProductId FK, Quantity)   PK = (OrderId, ProductId)
```

### 3NF: Dạng chuẩn 3

**Quy tắc:** Đạt 2NF **và** không có **phụ thuộc bắc cầu**: cột không khóa **không** phụ thuộc vào cột không khóa khác.

**Vi phạm:** Trong `Orders`: `OrderId → CustomerPhone → CustomerName` (tên khách phụ thuộc vào khách, không phụ thuộc vào đơn hàng).

**Sửa:**

```
Customers(CustomerId PK, CustomerName, CustomerPhone)
Orders(OrderId PK, OrderDate, CustomerId FK)
Products(ProductId PK, ProductName, UnitPrice)
OrderItems(OrderId FK, ProductId FK, Quantity, UnitPrice)
```

> **Câu nhớ 1NF–3NF:** Mỗi cột không khóa phải phụ thuộc vào *"the key (1NF), the whole key (2NF), and nothing but the key (3NF)"*.

> **Vì sao `OrderItems` vẫn có `UnitPrice`?** Giá sản phẩm có thể đổi sau này; đơn hàng cũ phải giữ **giá tại thời điểm mua**. Đây là dữ liệu lịch sử, **không phải dư thừa**. Hay bị hỏi.

### BCNF (Boyce–Codd Normal Form)

**Quy tắc:** Với mọi phụ thuộc hàm `X → Y`, **X phải là siêu khóa**. Chặt hơn 3NF; hiếm khi khác 3NF trong thực tế.

**Ví dụ:** `Teaching(Student, Subject, Teacher)`, mỗi giáo viên chỉ dạy một môn (`Teacher → Subject`), nhưng `Teacher` không phải khóa → vi phạm BCNF. Tách thành `TeacherSubject(Teacher, Subject)` và `StudentTeacher(Student, Teacher)`.

### Sơ đồ ER sau chuẩn hóa

```mermaid
erDiagram
    CUSTOMERS ||--o{ ORDERS : "đặt"
    ORDERS ||--|{ ORDER_ITEMS : "gồm"
    PRODUCTS ||--o{ ORDER_ITEMS : "nằm trong"

    CUSTOMERS {
        int CustomerId PK
        string CustomerName
        string CustomerPhone
    }
    ORDERS {
        int OrderId PK
        date OrderDate
        int CustomerId FK
    }
    ORDER_ITEMS {
        int OrderId PK, FK
        int ProductId PK, FK
        int Quantity
        decimal UnitPrice
    }
    PRODUCTS {
        int ProductId PK
        string ProductName
        decimal UnitPrice
    }
```

### Ưu / nhược của chuẩn hóa

| Ưu | Nhược |
|----|-------|
| Không dư thừa, tiết kiệm dung lượng | Truy vấn cần **nhiều JOIN** → đọc chậm hơn |
| Không bất thường khi thêm/sửa/xóa | Truy vấn báo cáo phức tạp |
| Dữ liệu nhất quán, ghi nhanh | |

---

## 3. Denormalization (Phi chuẩn hóa)

**Định nghĩa:** **Cố ý thêm dư thừa** vào database đã chuẩn hóa để **tăng tốc đọc**, đánh đổi bằng chi phí ghi và rủi ro không nhất quán.

> Denormalization **không phải** là "không chuẩn hóa". Phải chuẩn hóa trước, rồi mới phi chuẩn hóa **có chủ đích** ở chỗ cần.

### Kỹ thuật phổ biến

| Kỹ thuật | Ví dụ |
|----------|-------|
| **Cột tính sẵn (pre-computed)** | Lưu `Orders.TotalAmount` thay vì mỗi lần `SUM` từ `OrderItems` |
| **Sao chép cột** | Lưu `CustomerName` vào `Orders` để danh sách đơn hàng khỏi JOIN `Customers` |
| **Cột đếm** | `Products.ReviewCount`, `Posts.CommentCount` |
| **Bảng tổng hợp** | `DailySales(Date, TotalRevenue, OrderCount)` cập nhật cuối ngày |
| **Gộp bảng** | Gộp bảng quan hệ 1–1 hay đọc cùng nhau |
| **Materialized / Indexed View** | Database tự lưu kết quả của một view phức tạp |

### Giữ dữ liệu dư thừa nhất quán bằng cách nào?

- Cập nhật trong **cùng transaction** ở tầng ứng dụng
- **Trigger** trong database
- **Job định kỳ** tính lại (chấp nhận trễ)
- **Sự kiện** (event): `OrderPlaced` → cập nhật bảng thống kê (liên hệ Observer pattern)

### Khi nào nên / không nên

| Nên | Không nên |
|-----|-----------|
| Đọc nhiều hơn ghi rất nhiều | Dữ liệu thay đổi liên tục |
| Truy vấn JOIN chậm đã **đo được** | Chưa có số liệu chứng minh chậm |
| Báo cáo, dashboard, tìm kiếm | Dữ liệu cần chính xác tuyệt đối mà không có cơ chế đồng bộ |

### So sánh

| Tiêu chí | Normalization | Denormalization |
|----------|---------------|-----------------|
| Mục tiêu | Toàn vẹn dữ liệu | Hiệu năng đọc |
| Dư thừa | Tối thiểu | Có chủ đích |
| Đọc | Chậm hơn (JOIN) | Nhanh hơn |
| Ghi | Nhanh, đơn giản | Chậm hơn (cập nhật nhiều chỗ) |
| Phù hợp | OLTP | OLAP, báo cáo |

---

## 4. OLTP vs OLAP

Cầu nối giữa phần 2–3 và phần 5.

| Tiêu chí | OLTP (Online Transaction Processing) | OLAP (Online Analytical Processing) |
|----------|--------------------------------------|-------------------------------------|
| Mục đích | Vận hành hằng ngày | Phân tích, báo cáo |
| Ví dụ | Đặt hàng, thanh toán, đăng ký | "Doanh thu theo vùng theo quý" |
| Thao tác | Nhiều giao dịch nhỏ, INSERT/UPDATE | Ít truy vấn nhưng quét **rất nhiều** dòng |
| Thiết kế | **Chuẩn hóa** (3NF) | **Phi chuẩn hóa**: Star / Snowflake schema |
| Dữ liệu | Hiện tại | Lịch sử nhiều năm |
| Hệ thống | SQL Server, PostgreSQL, MySQL | Data Warehouse: BigQuery, Snowflake, Synapse |

Dữ liệu chuyển từ OLTP sang OLAP qua quy trình **ETL** (Extract → Transform → Load) hoặc **ELT**.

---

## 5. Fact & Dimension tables

Khái niệm của **Dimensional Modeling** (Ralph Kimball), dùng trong Data Warehouse.

| | **Fact table** (bảng sự kiện) | **Dimension table** (bảng chiều) |
|-|-------------------------------|----------------------------------|
| Chứa | **Số đo** (measures) của sự kiện nghiệp vụ | **Ngữ cảnh mô tả**: ai, cái gì, ở đâu, khi nào |
| Ví dụ cột | `Quantity`, `Revenue`, `Discount` | `ProductName`, `Category`, `City`, `Month` |
| Số dòng | **Rất nhiều** (hàng triệu, tỷ) | Ít hơn nhiều |
| Thay đổi | Chỉ thêm mới | Ít thay đổi |
| Khóa | FK tới các dimension | PK là **surrogate key** (số tự tăng) |
| Câu hỏi | "**Bao nhiêu**?" | "**Theo** cái gì?" |

**Mẹo nhận biết:** trong câu hỏi *"Tổng **doanh thu** theo **danh mục sản phẩm** theo **tháng**"*: doanh thu là **fact**, danh mục và tháng là **dimension**.

### Grain (Độ chi tiết)

**Grain** = một dòng trong fact table đại diện cho **cái gì**. Phải xác định **đầu tiên** khi thiết kế.
Ví dụ: *"Một dòng = một sản phẩm trong một đơn hàng"* (chi tiết nhất) hoặc *"Một dòng = doanh thu một cửa hàng trong một ngày"* (tổng hợp).

### Star Schema (Lược đồ hình sao)

Fact ở giữa, các dimension xung quanh, **dimension đã phi chuẩn hóa** (một bảng phẳng).

```mermaid
erDiagram
    FACT_SALES }o--|| DIM_DATE : ""
    FACT_SALES }o--|| DIM_PRODUCT : ""
    FACT_SALES }o--|| DIM_CUSTOMER : ""
    FACT_SALES }o--|| DIM_STORE : ""

    FACT_SALES {
        int DateKey FK
        int ProductKey FK
        int CustomerKey FK
        int StoreKey FK
        int Quantity
        decimal Revenue
        decimal Discount
    }
    DIM_DATE {
        int DateKey PK
        date FullDate
        int Day
        int Month
        int Quarter
        int Year
        bool IsWeekend
    }
    DIM_PRODUCT {
        int ProductKey PK
        string ProductName
        string Category
        string Brand
    }
    DIM_CUSTOMER {
        int CustomerKey PK
        string CustomerName
        string City
        string Segment
    }
    DIM_STORE {
        int StoreKey PK
        string StoreName
        string Region
    }
```

**Truy vấn mẫu:**

```sql
SELECT d.Year, d.Month, p.Category, SUM(f.Revenue) AS TotalRevenue
FROM FactSales f
JOIN DimDate d    ON f.DateKey = d.DateKey
JOIN DimProduct p ON f.ProductKey = p.ProductKey
GROUP BY d.Year, d.Month, p.Category;
```

### Snowflake Schema (Lược đồ bông tuyết)

Dimension được **chuẩn hóa tiếp** thành nhiều bảng: `DimProduct → DimCategory → DimDepartment`.

| | Star | Snowflake |
|-|------|-----------|
| Dimension | Phẳng, phi chuẩn hóa | Chuẩn hóa thành nhiều bảng |
| Số JOIN | Ít | Nhiều |
| Tốc độ truy vấn | Nhanh hơn | Chậm hơn |
| Dung lượng | Dư thừa hơn | Tiết kiệm hơn |
| Độ dễ hiểu | Dễ | Phức tạp hơn |
| Dùng khi | **Mặc định** | Dimension rất lớn, nhiều cấp |

### Các loại measure

| Loại | Ý nghĩa | Ví dụ |
|------|---------|-------|
| **Additive** | Cộng được theo **mọi** dimension | Doanh thu, số lượng |
| **Semi-additive** | Cộng theo **một số** dimension, không cộng theo thời gian | Số dư tài khoản, tồn kho |
| **Non-additive** | Không cộng được | Tỷ lệ %, đơn giá |

### Các loại Fact table

| Loại | Ví dụ |
|------|-------|
| **Transaction** | Mỗi dòng một giao dịch bán hàng |
| **Periodic Snapshot** | Tồn kho cuối mỗi ngày |
| **Accumulating Snapshot** | Một đơn hàng với các mốc: đặt → thanh toán → giao → nhận |

### Slowly Changing Dimension (SCD)

Khách hàng chuyển từ Hà Nội vào TP.HCM; doanh thu cũ tính cho thành phố nào?

| Loại | Cách làm | Lịch sử |
|------|----------|---------|
| **SCD Type 1** | Ghi đè giá trị cũ | Mất lịch sử |
| **SCD Type 2** | Thêm **dòng mới** với `ValidFrom`, `ValidTo`, `IsCurrent` | Giữ đầy đủ lịch sử (phổ biến nhất) |
| **SCD Type 3** | Thêm cột `PreviousCity` | Chỉ giữ giá trị trước đó |

---

## 6. Câu hỏi tự luận thường gặp

<details><summary><b>Câu 1.</b> Chuẩn hóa là gì? Trình bày 1NF, 2NF, 3NF có ví dụ.</summary>

Định nghĩa → 3 loại anomaly → đi một ví dụ từ bảng chưa chuẩn hóa qua 1NF, 2NF, 3NF (như mục 2), mỗi bước nêu **quy tắc**, **điểm vi phạm**, **cách tách**. Kết thúc bằng sơ đồ ER.
</details>

<details><summary><b>Câu 2.</b> Khi nào nên denormalize? Cho ví dụ và cách giữ dữ liệu nhất quán.</summary>

Định nghĩa (cố ý, sau khi đã chuẩn hóa) → 2–3 kỹ thuật kèm ví dụ → bảng nên/không nên → cách đồng bộ (transaction, trigger, job, event) → bảng so sánh với normalization.
</details>

<details><summary><b>Câu 3.</b> Phân biệt fact table và dimension table. Vẽ star schema cho bài toán bán hàng.</summary>

Bảng so sánh → định nghĩa grain → vẽ star schema 1 fact + 3–4 dim → viết một truy vấn mẫu → phân biệt additive / non-additive.
</details>

<details><summary><b>Câu 4.</b> So sánh Star và Snowflake schema.</summary>

Vẽ cả hai (snowflake: tách `DimProduct → DimCategory`), kẻ bảng so sánh, kết luận Star là mặc định.
</details>

<details><summary><b>Câu 5.</b> Phân biệt OLTP và OLAP. Vì sao OLTP chuẩn hóa còn OLAP phi chuẩn hóa?</summary>

OLTP ghi nhiều → cần tránh anomaly → chuẩn hóa. OLAP đọc/quét nhiều, ít ghi → giảm JOIN → phi chuẩn hóa. Nêu ETL là cầu nối.
</details>

---

## 7. Bài luyện viết tay

1. Chuẩn hóa bảng sau lên 3NF, vẽ sơ đồ ER kết quả:

   | StudentId | StudentName | ClassId | ClassName | TeacherName | Courses |
   |-----------|-------------|---------|-----------|-------------|---------|
   | S1 | An | C1 | 10A1 | Cô Lan | Toán: 8, Văn: 7 |
   | S2 | Bình | C1 | 10A1 | Cô Lan | Toán: 9 |

2. Thiết kế **star schema** cho hệ thống đặt phòng khách sạn: xác định grain, fact table, 4 dimension, phân loại các measure.
3. Đề xuất 2 điểm denormalize cho bài 1 nếu màn hình "Bảng điểm lớp" bị chậm, và cách giữ dữ liệu nhất quán.

Tiếp theo: [05 · API Documentation](../05-api-documentation/)
