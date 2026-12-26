# Design Patterns

**Design pattern**: giải pháp đã kiểm chứng cho vấn đề thiết kế lặp lại (không phải code copy). Nhóm Gang of Four (1994) chia 23 pattern thành 3 loại: Creational (khởi tạo), Structural (cấu trúc), Behavioral (hành vi).

Mỗi pattern một thư mục, bên trong có 3 output:

| Thư mục | Nội dung |
| --- | --- |
| `<pattern>/1-example/` | Ví dụ thực tế bằng hình ảnh, code sample, cách dùng unit test |
| `<pattern>/2-dotnet/` | Ví dụ thực tế trong .NET |
| `<pattern>/3-exercise/` | Bài tập nâng cao: đề bài, lời giải, unit test |

Sơ đồ tư duy ở [mindmap/](mindmap/) ([bản chữ](mindmap/mindmap.md), [ảnh](<mindmap/design patterns.png>)).

Mới học hoặc cần ôn nhanh: [on-thi.md](on-thi.md) (dịch từng từ, code ngắn, bài tập có lời giải).

Chạy toàn bộ test: `dotnet test`. Chạy riêng một pattern: `dotnet test --filter "FullyQualifiedName~Tests.Strategy"`.

## Danh sách pattern

| Nhóm | Pattern | Ý định | Đời thực | Trong .NET |
| --- | --- | --- | --- | --- |
| Behavioral | [Strategy](strategy/) | Đóng gói thuật toán để đổi lúc chạy | Google Maps chọn ô tô/xe máy | `IComparer<T>`, `JsonNamingPolicy` |
| Behavioral | [Observer](observer/) | Đổi trạng thái tự báo cho nhiều object | Đăng ký kênh YouTube | `event`, `IObservable<T>` |
| Behavioral | [Chain of Responsibility](chain-of-responsibility/) | Chuyển request qua chuỗi handler | Tổng đài chuyển cấp | Middleware pipeline |
| Behavioral | [Template Method](template-method/) | Lớp cha giữ khung, lớp con điền bước | Công thức pha đồ uống | `BackgroundService` |
| Creational | [Factory Method](factory-method/) | Giao việc tạo object cho lớp con/hàm riêng | Gọi món theo tên | `ILoggerFactory`, `IHttpClientFactory` |
| Creational | [Builder](builder/) | Tạo object phức tạp từng bước | Gọi bánh mì chọn từng lớp | `StringBuilder`, `WebApplicationBuilder` |
| Creational | [Singleton](singleton/) | Đảm bảo một class chỉ có một instance | Một quốc gia một chính phủ | `AddSingleton`, `Lazy<T>` |
| Structural | [Adapter](adapter/) | Đổi interface này sang interface client cần | Cục chuyển ổ cắm | `StreamReader` |
| Structural | [Decorator](decorator/) | Bọc object để thêm hành vi | Cà phê thêm sữa, kem | `GZipStream`, `BufferedStream` |
| Structural | [Facade](facade/) | Interface đơn giản cho hệ thống con | Nút "Xem phim" trên remote | `HttpClient`, `File.ReadAllText` |

## Cặp dễ nhầm

| Cặp | Khác nhau |
| --- | --- |
| Strategy vs Template Method | Strategy dùng composition (đổi lúc chạy); Template Method dùng kế thừa (cố định lúc biên dịch) |
| Decorator vs Adapter | Decorator giữ nguyên interface, thêm hành vi; Adapter đổi interface |
| Adapter vs Facade | Adapter làm khớp một class; Facade đơn giản hóa cả hệ thống con |
| Decorator vs Chain of Responsibility | Decorator chạy hết các lớp bọc; Chain có thể dừng chuỗi |
| Factory Method vs Builder | Factory tạo một bước (chọn loại); Builder tạo một object nhiều bước |

Trình bày một pattern: tên + nhóm, vấn đề, ví dụ đời thực, sơ đồ class, code khung, unit test AAA, ví dụ .NET, ưu/nhược và khi nào không dùng.
