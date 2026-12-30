[← Mục lục Nền tảng](README.md)

# 03 · Cách đọc đề và đặt tên

Không có quy định cứng tên hàm trong OOP (trừ khi đề có sẵn unit test ép tên). Khi đọc một đề bài bất kỳ, chỉ cần nhặt **danh từ** và **động từ** để trả lời 3 câu hỏi dưới đây.

## 1. Công thức đặt tên 3 hàm (áp dụng cho Factory Method)

| Vị trí | Câu hỏi cần trả lời | Ví dụ (Vé) | Ví dụ (Thú cưng) |
| --- | --- | --- | --- |
| **Hàm của interface sản phẩm** | *"Sản phẩm đó làm việc gì?"* | `ITicket.Print(...)` | `IPet.Speak(...)` |
| **Hàm Factory Method (`protected abstract`)** | *Ghép `Create` + tên sản phẩm* | `CreateTicket()` | `CreatePet()` |
| **Hàm quy trình chung (`public` ở lớp cha)** | *"Bên ngoài gọi lớp cha để làm gì?"* | `TicketCounter.Issue(...)` | `PetHouse.Call(...)` |

> Nếu lỡ bí từ tiếng Anh, cứ đặt tạm `Process(...)` hoặc `Execute(...)` thì code vẫn **đúng 100% pattern** — miễn là cấu trúc trách nhiệm tách bạch đúng.

## 2. Công thức 1 – 2 – 1 – 2 khi viết từ trang trắng

Bí ý tưởng không biết bắt đầu gõ từ đâu? Cứ đi đúng thứ tự 4 bước (6 khối nhỏ):

1. **1 `interface`** — sản phẩm chung làm được gì?
2. **2 `class`** — hai sản phẩm cụ thể implement interface đó.
3. **1 `abstract class`** — lớp cha chứa `protected abstract` (chỗ trống) + 1 hàm `public` (quy trình chung).
4. **2 `class` con** — kế thừa lớp cha, mỗi lớp chỉ `override` đúng 1 dòng `new`.

## 3. Thử áp vào đề **Ngày 2** trong `05-FactoryMethod`

Đề bài trong [05-FactoryMethod/Exercise.cs](../DesignPatterns/05-FactoryMethod/Exercise.cs):
> *"Hệ thống **xuất hóa đơn** hỗ trợ PDF, Excel và HTML; mỗi trình xuất tự tạo **đối tượng định dạng** riêng nhưng dùng chung quy trình gắn tiêu đề và tổng kết."*

Nhặt thẳng từ khóa trong đề ra khung tên (tự hoàn thiện phần thân):

- **Interface sản phẩm:** `IInvoiceFormatter` → động từ: `Format(string body)`
- **Các sản phẩm cụ thể:** `PdfFormatter`, `ExcelFormatter`, `HtmlFormatter`
- **Hàm tạo ở lớp cha:** `protected abstract IInvoiceFormatter CreateFormatter();`
- **Lớp cha:** `InvoiceExporter` → hàm chung bên ngoài gọi: `Export(string body)`
- **Các lớp con:** `PdfExporter`, `ExcelExporter`, `HtmlExporter`

## 4. Gặp ở đâu trong repo

- [05-FactoryMethod/Example.cs](../DesignPatterns/05-FactoryMethod/Example.cs) — `IMessageSender.Send`, `CreateSender`, `SchoolNotice.Send`.
- [05-FactoryMethod/Exercise.cs](../DesignPatterns/05-FactoryMethod/Exercise.cs) — cả 3 bài Ngày 1 (`TicketCounter`, `PetHouse`) và đề Ngày 2, Ngày 3 để bạn tự luyện.

## 5. Bài tập mini

Đọc câu đề: *"Hai lò bánh dùng chung quy trình nướng và đóng hộp: một lò làm bánh mì, một lò làm bánh ngọt."*
Hãy tự ghi ra 4 tên: **interface + hàm**, **hàm `Create...`**, **lớp cha + hàm `public`**, **2 lớp con**.

<details>
<summary>Đáp án</summary>

- Interface sản phẩm: `IBread` (hoặc `ICake`) với hàm `Bake()`
- Hàm tạo: `protected abstract IBread CreateBread();`
- Lớp cha: `Bakery` với hàm `public string Produce()`
- Hai lớp con: `BaguetteBakery`, `SweetBreadBakery` (hoặc tên tương đương miễn rõ nghĩa).

</details>
