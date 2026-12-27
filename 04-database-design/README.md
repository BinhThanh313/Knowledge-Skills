# Database Design 

| Chủ đề | Câu trả lời ngắn | Ví dụ |
|---|---|---|
| **Normalization** | Tổ chức dữ liệu để giảm trùng lặp và tránh lỗi khi thêm, sửa, xóa. | Tách khách hàng khỏi đơn hàng. |
| **Denormalization** | Lưu thêm dữ liệu có chủ đích để đọc nhanh hơn, đổi lại phải giữ các bản sao nhất quán. | Lưu sẵn tổng tiền đơn hàng. |
| **Fact & Dimension** | Fact ghi nhận sự kiện và số đo. Dimension mô tả ngữ cảnh để phân tích. | Bán **bao nhiêu** bút **theo từng tháng**? |

## 1. Normalization — Chuẩn hóa

**Cách nhớ 1NF → 2NF → 3NF** · Một ô một giá trị → Phụ thuộc toàn bộ khóa → Loại bỏ phụ thuộc bắc cầu.

### Ví dụ từ một đơn hàng

Đơn 101 của khách C1 (Nam) lưu cả danh sách `Bút × 2, Vở × 5` trong một ô. Giả sử mỗi sản phẩm chỉ xuất hiện một lần trong mỗi đơn.

**1NF — Mỗi ô chứa một giá trị nguyên tử.** Tách từng sản phẩm thành một dòng.

| OrderId | CustomerId | CustomerName | ProductId | ProductName | Quantity | SalePrice (đ) |
|---|---|---|---|---|---:|---:|
| 101 | C1 | Nam | P1 | Bút | 2 | 5.000 |
| 101 | C1 | Nam | P2 | Vở | 5 | 10.000 |

Khóa chính ghép là `(OrderId, ProductId)`. Chỉ biết mã đơn thì chưa biết khách mua bao nhiêu **bút**.

**2NF — Đạt 1NF và mọi thuộc tính ngoài khóa đều phụ thuộc đầy đủ vào từng khóa ứng viên.** Xét hai phần của khóa ghép trong ví dụ.

| Biết gì? | Xác định được gì? | Tách vào bảng |
|---|---|---|
| Mã đơn | Mã khách, tên khách | Orders |
| Mã sản phẩm | Tên sản phẩm | Products |
| Cả mã đơn và mã sản phẩm | Số lượng, đơn giá lúc mua | OrderItems |

**3NF — Đạt 2NF và loại bỏ phụ thuộc bắc cầu của thuộc tính ngoài khóa vào khóa.** Trong bảng Orders, ta có `OrderId → CustomerId → CustomerName`. Tách tên khách sang Customers và giữ CustomerId trong Orders để liên kết.

### Sơ đồ sau khi chuẩn hóa

```mermaid
erDiagram
    Customers ||--o{ Orders : "đặt"
    Orders ||--|{ OrderItems : "gồm"
    Products ||--o{ OrderItems : "xuất hiện trong"
    Customers {
        string CustomerId PK
        string CustomerName
    }
    Orders {
        int OrderId PK
        string CustomerId FK
    }
    OrderItems {
        int OrderId PK, FK
        string ProductId PK, FK
        int Quantity
        decimal SalePrice
    }
    Products {
        string ProductId PK
        string ProductName
    }
```

**Vẽ tay** — Nối Customers **1–N** Orders. Đặt OrderItems giữa Orders và Products để tách quan hệ **N–N** thành hai quan hệ **1–N**. Gạch chân khóa chính (PK) và đánh dấu khóa ngoại (FK).

**Ba lỗi cần tránh** khi lưu thông tin khách cùng đơn hàng

- **Thêm** — Chưa có đơn thì không lưu được khách mới.
- **Sửa** — Đổi tên ở một dòng nhưng bỏ sót dòng khác.
- **Xóa** — Xóa đơn cuối cùng làm mất thông tin khách.

## 2. Denormalization — Phi chuẩn hóa

**Khi nào dùng?** Khi đo thấy việc tính tổng cho từng đơn làm chậm truy vấn thường dùng, có thể lưu sẵn kết quả vào Orders.

| OrderId | CustomerId | TotalAmount (đ) |
|---|---|---:|
| 101 | C1 | 60.000 |

Đơn 101 có tổng tiền **2 × 5.000 + 5 × 10.000 = 60.000 đồng**. Nếu khách mua thêm một chiếc bút, phải sửa số lượng thành 3 và tổng tiền thành 65.000 đồng trong cùng một giao dịch để tránh lệch dữ liệu.

**Vẽ tay** — Giữ sơ đồ ở phần 1, thêm cột `TotalAmount` vào Orders. Ghi cạnh bảng công thức `SUM(Quantity × SalePrice)`.

> **Dễ nhầm** — SalePrice lưu giá tại thời điểm mua. Giá bán hiện tại có thể thay đổi, nên cần giữ giá lịch sử để tính đúng tiền đơn cũ.

## 3. Fact & Dimension Tables — Bảng sự kiện và bảng chiều

**Câu hỏi mẫu** — Trong tháng 12, cửa hàng bán được bao nhiêu chiếc bút và thu về bao nhiêu tiền?

| Thành phần | Cách nhận biết | Ví dụ |
|---|---|---|
| Grain | Một dòng đại diện cho điều gì? | Một sản phẩm trong một đơn hàng |
| FactSales | Đo bao nhiêu? | Quantity, Revenue |
| DimProduct | Bán gì? | Bút, vở |
| DimDate | Khi nào? | Tháng 12 |
| DimCustomer | Bán cho ai? | Nam |

Với đơn 101, FactSales có **hai dòng**. Dòng bút ghi 2 chiếc và 10.000 đồng. Dòng vở ghi 5 quyển và 50.000 đồng.

### Star Schema — Sơ đồ hình sao

```mermaid
erDiagram
    DimDate ||--o{ FactSales : "ngày bán"
    DimProduct ||--o{ FactSales : "sản phẩm"
    DimCustomer ||--o{ FactSales : "khách mua"
    FactSales {
        int OrderId PK
        string ProductId PK, FK
        int DateKey FK
        string CustomerId FK
        int Quantity
        decimal Revenue
    }
    DimDate {
        int DateKey PK
        int Month
        int Year
    }
    DimProduct {
        string ProductId PK
        string ProductName
    }
    DimCustomer {
        string CustomerId PK
        string CustomerName
    }
```

**Vẽ tay** — Đặt FactSales ở giữa, ghi số lượng và doanh thu. Vẽ ba bảng chiều xung quanh. Nối khóa chính của mỗi bảng chiều với khóa ngoại tương ứng ở FactSales, đặt phía **N** ở FactSales.

## Tự kiểm tra trên giấy

- [ ] Từ đơn 101, giải thích vì sao tách Products ở 2NF và Customers ở 3NF.
- [ ] Thêm TotalAmount vào sơ đồ và giải thích cách cập nhật khi số lượng thay đổi.
- [ ] Vẽ Star Schema, nêu ý nghĩa một dòng FactSales và chỉ ra bảng dùng để lọc theo tháng.
