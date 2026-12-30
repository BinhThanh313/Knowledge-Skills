[← Về danh sách 10 bài](../README.md)

# Nền tảng OOP & C# cho 10 Design Pattern

Tài liệu ôn lại toàn bộ lý thuyết nền tảng theo đúng lộ trình **C# → OOP → Áp dụng vào Design Pattern**.

## Lộ trình gợi ý

1. Đọc **Phần 1 – C#** để quen cú pháp, kiểu dữ liệu, hàm, collection, generic, delegate/event.
2. Đọc **Phần 2 – OOP** (đặc biệt mục **2.3**) để nắm rõ cách tách trách nhiệm và thay đổi hành vi không sửa code cũ.
3. Đọc **Phần 3 – Cách đọc đề và đặt tên** để tự tin bắt đầu từ trang trắng.
4. Quay lại làm bài tập trong các thư mục `DesignPatterns/*/Exercise.cs`.

---

## 1. C# – Nền tảng ngôn ngữ

| Kiến thức | Hiểu đơn giản | Bài học |
| --- | --- | --- |
| Variable | Biến lưu trữ dữ liệu | [01 · Biến, kiểu dữ liệu, toán tử](01-CSharp/01-Bien-KieuDuLieu-ToanTu.md) |
| Data Type | Kiểu dữ liệu như `int`, `string`, `bool` | [01 · Biến, kiểu dữ liệu, toán tử](01-CSharp/01-Bien-KieuDuLieu-ToanTu.md) |
| Operator | Toán tử tính toán, so sánh | [01 · Biến, kiểu dữ liệu, toán tử](01-CSharp/01-Bien-KieuDuLieu-ToanTu.md) |
| Condition | Xử lý điều kiện `if`, `else`, `switch` | [02 · Điều kiện & vòng lặp](01-CSharp/02-DieuKien-VongLap.md) |
| Loop | Lặp lại công việc `for`, `foreach`, `while` (+ `yield`) | [02 · Điều kiện & vòng lặp](01-CSharp/02-DieuKien-VongLap.md) |
| Method | Hàm thực hiện một công việc | [03 · Hàm, tham số & giá trị trả về](01-CSharp/03-Ham-ThamSo-TraVe.md) |
| Parameter | Dữ liệu đầu vào của hàm | [03 · Hàm, tham số & giá trị trả về](01-CSharp/03-Ham-ThamSo-TraVe.md) |
| Return | Kết quả trả về của hàm | [03 · Hàm, tham số & giá trị trả về](01-CSharp/03-Ham-ThamSo-TraVe.md) |
| Array | Mảng dữ liệu có kích thước cố định | [04 · Mảng & Collection](01-CSharp/04-Mang-Collection.md) |
| Collection | Tập hợp dữ liệu như `List`, `Dictionary`, `Stack`, `Queue` | [04 · Mảng & Collection](01-CSharp/04-Mang-Collection.md) |
| Exception | Xử lý ngoại lệ | [05 · Exception](01-CSharp/05-Exception.md) |
| Generic | Viết code dùng được với nhiều kiểu dữ liệu | [06 · Generic](01-CSharp/06-Generic.md) |
| Delegate | Biến có thể tham chiếu đến hàm | [07 · Delegate & Event](01-CSharp/07-Delegate-Event.md) |
| Event | Cơ chế phát và nhận thông báo | [07 · Delegate & Event](01-CSharp/07-Delegate-Event.md) |

---

## 2. OOP – Lập trình hướng đối tượng

| Mục | Nội dung | Bài học |
| --- | --- | --- |
| **2.1** | Các thành phần cơ bản: Class, Object, Field, Property, Method, Constructor, Access Modifier, `partial class` (ví dụ chiếc ô tô) | [01 · Thành phần cơ bản](02-OOP/01-Thanh-Phan-Co-Ban.md) |
| **2.2** | Bốn tính chất OOP: Encapsulation, Inheritance, Polymorphism, Abstraction | [02 · Bốn tính chất OOP](02-OOP/02-Bon-Tinh-Chat.md) |
| **2.3** | Kiến thức đặc biệt quan trọng với Design Pattern: Interface, Abstract Class, `virtual`, Override, Overload, Composition, Dependency Injection | [03 · Kiến thức cho Design Pattern](02-OOP/03-Kien-Thuc-Cho-Design-Pattern.md) |

---

## 3. Áp dụng vào bài tập Design Pattern

- [Cách đọc đề và đặt tên](03-Cach-Doc-De-Va-Dat-Ten.md) — công thức suy ra tên interface/class/method từ đề bài và công thức 1–2–1–2 cho Factory Method.
