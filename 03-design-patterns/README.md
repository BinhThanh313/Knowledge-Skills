# Design Patterns

**Design pattern**: giải pháp đã kiểm chứng cho vấn đề thiết kế lặp lại (không phải code copy). Nhóm Gang of Four (1994) chia 23 pattern thành 3 loại: Creational (khởi tạo), Structural (cấu trúc), Behavioral (hành vi).

| Thư mục | Nội dung |
| --- | --- |
| [docs/](docs/) | Mỗi pattern một bài; bài mới chép từ [_template.md](docs/_template.md) |
| [src/](src/) | Code và unit test của cả 10 pattern, mỗi pattern một thư mục |
| [mindmap/](mindmap/) | Sơ đồ tư duy ([bản chữ](mindmap/mindmap.md), [ảnh](<mindmap/design patterns.png>)) |

Chạy toàn bộ test: `dotnet test src/DesignPatterns.sln`

## Danh sách pattern

| Nhóm | Pattern | Ý định | Đời thực | Trong .NET |
| --- | --- | --- | --- | --- |
| Behavioral | [Strategy](docs/strategy.md) | Đóng gói thuật toán để đổi lúc chạy | Google Maps chọn ô tô/xe máy | `IComparer<T>`, `JsonNamingPolicy` |
| Behavioral | [Observer](docs/observer.md) | Đổi trạng thái tự báo cho nhiều object | Đăng ký kênh YouTube | `event`, `IObservable<T>` |
| Behavioral | [Chain of Responsibility](docs/chain-of-responsibility.md) | Chuyển request qua chuỗi handler | Tổng đài chuyển cấp | Middleware pipeline |
| Behavioral | [Template Method](docs/template-method.md) | Lớp cha giữ khung, lớp con điền bước | Công thức pha đồ uống | `BackgroundService` |
| Creational | [Factory Method](docs/factory-method.md) | Giao việc tạo object cho lớp con/hàm riêng | Gọi món theo tên | `ILoggerFactory`, `IHttpClientFactory` |
| Creational | [Builder](docs/builder.md) | Tạo object phức tạp từng bước | Gọi bánh mì chọn từng lớp | `StringBuilder`, `WebApplicationBuilder` |
| Creational | [Singleton](docs/singleton.md) | Đảm bảo một class chỉ có một instance | Một quốc gia một chính phủ | `AddSingleton`, `Lazy<T>` |
| Structural | [Adapter](docs/adapter.md) | Đổi interface này sang interface client cần | Cục chuyển ổ cắm | `StreamReader` |
| Structural | [Decorator](docs/decorator.md) | Bọc object để thêm hành vi | Cà phê thêm sữa, kem | `GZipStream`, `BufferedStream` |
| Structural | [Facade](docs/facade.md) | Interface đơn giản cho hệ thống con | Nút "Xem phim" trên remote | `HttpClient`, `File.ReadAllText` |

## Cặp dễ nhầm

| Cặp | Khác nhau |
| --- | --- |
| Strategy vs Template Method | Strategy dùng composition (đổi lúc chạy); Template Method dùng kế thừa (cố định lúc biên dịch) |
| Decorator vs Adapter | Decorator giữ nguyên interface, thêm hành vi; Adapter đổi interface |
| Adapter vs Facade | Adapter làm khớp một class; Facade đơn giản hóa cả hệ thống con |
| Decorator vs Chain of Responsibility | Decorator chạy hết các lớp bọc; Chain có thể dừng chuỗi |
| Factory Method vs Builder | Factory tạo một bước (chọn loại); Builder tạo một object nhiều bước |

Trình bày một pattern: tên + nhóm, vấn đề, ví dụ đời thực, sơ đồ class, code khung, unit test AAA, ví dụ .NET, ưu/nhược và khi nào không dùng.
