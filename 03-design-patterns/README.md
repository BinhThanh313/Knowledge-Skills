# 03 · Design Patterns

> Cheatsheet ôn thi tự luận. Mỗi pattern có **3 output** theo yêu cầu:
> 1. **Ví dụ thực tế**: hình ảnh (sơ đồ), code mẫu, unit test
> 2. **Ví dụ trong framework** (.NET)
> 3. **Bài tập nâng cao**: code + unit test

## Design pattern là gì?

**Định nghĩa:** Giải pháp **đã được kiểm chứng** cho một **vấn đề thiết kế lặp đi lặp lại**. Pattern không phải code để copy, mà là một *khuôn mẫu* để áp dụng vào hoàn cảnh cụ thể.

Nguồn gốc: cuốn *Design Patterns* (1994) của nhóm **Gang of Four (GoF)**: Gamma, Helm, Johnson, Vlissides, gồm 23 pattern chia 3 nhóm.

| Nhóm | Giải quyết | Pattern trong lộ trình |
|------|-----------|------------------------|
| **Creational** (khởi tạo) | Tạo object thế nào cho linh hoạt | [Factory Method](factory-method.md), [Builder](builder.md), [Singleton](singleton.md) |
| **Structural** (cấu trúc) | Ghép class/object thành cấu trúc lớn hơn | [Adapter](adapter.md), [Decorator](decorator.md), [Facade](facade.md) |
| **Behavioral** (hành vi) | Phân chia trách nhiệm, giao tiếp giữa object | [Strategy](strategy.md), [Observer](observer.md), [Chain of Responsibility](chain-of-responsibility.md), [Template Method](template-method.md) |

## Bảng tra nhanh

| Pattern | Ý định (một câu) | Ví dụ đời thực | Trong .NET |
|---------|------------------|----------------|------------|
| [Strategy](strategy.md) | Đóng gói các thuật toán thay thế được cho nhau | Chọn ô tô / xe máy / đi bộ trên Google Maps | `IComparer<T>`, `JsonNamingPolicy` |
| [Observer](observer.md) | Một object đổi trạng thái → tự báo cho nhiều object theo dõi | Đăng ký kênh YouTube, có video mới thì nhận thông báo | `event`, `IObservable<T>` |
| [Chain of Responsibility](chain-of-responsibility.md) | Chuyển request qua một chuỗi handler, mỗi handler xử lý hoặc chuyển tiếp | Tổng đài: nhân viên → trưởng nhóm → quản lý | Middleware pipeline |
| [Template Method](template-method.md) | Lớp cha định nghĩa khung thuật toán, lớp con điền các bước | Công thức pha đồ uống: đun nước → pha → rót → thêm topping | `BackgroundService` |
| [Factory Method](factory-method.md) | Giao việc tạo object cho lớp con / phương thức riêng | Đặt món theo tên, bếp quyết định làm món nào | `ILoggerFactory`, `IHttpClientFactory` |
| [Builder](builder.md) | Tạo object phức tạp từng bước | Order Subway: chọn bánh → nhân → rau → sốt | `StringBuilder`, `WebApplicationBuilder` |
| [Singleton](singleton.md) | Đảm bảo một class chỉ có một instance | Một quốc gia chỉ có một chính phủ | `AddSingleton`, `Lazy<T>` |
| [Adapter](adapter.md) | Chuyển interface này thành interface khác mà client cần | Cục chuyển đổi ổ cắm | `StreamReader` |
| [Decorator](decorator.md) | Thêm hành vi cho object bằng cách bọc nó | Cà phê + sữa + đường + kem | `GZipStream`, `BufferedStream` |
| [Facade](facade.md) | Cung cấp interface đơn giản cho hệ thống con phức tạp | Nút "Xem phim" trên remote bật TV, loa, đèn | `HttpClient`, `File.ReadAllText` |

## Các cặp dễ nhầm (hay bị hỏi)

| Cặp | Khác nhau ở đâu |
|-----|-----------------|
| **Strategy vs Template Method** | Strategy dùng **composition** (truyền object thuật toán vào, đổi được lúc chạy); Template Method dùng **kế thừa** (lớp con override bước, cố định lúc biên dịch) |
| **Decorator vs Adapter** | Decorator **giữ nguyên** interface, thêm hành vi; Adapter **đổi** interface |
| **Adapter vs Facade** | Adapter làm **một** class khớp với interface có sẵn; Facade **đơn giản hóa** cả một hệ thống con nhiều class |
| **Decorator vs Chain of Responsibility** | Decorator: mọi lớp bọc **đều chạy**; Chain: một handler có thể **dừng chuỗi** |
| **Factory Method vs Builder** | Factory Method tạo object **trong một bước**, chọn loại nào; Builder tạo **một** object phức tạp **qua nhiều bước** |

## Cách trình bày một pattern khi làm bài

1. **Tên + nhóm** (creational / structural / behavioral)
2. **Vấn đề** nó giải quyết (không có nó thì code ra sao)
3. **Ví dụ đời thực**
4. **Sơ đồ class** (vẽ tay: interface ghi `<<interface>>`, mũi tên nét đứt tam giác rỗng = implements, nét liền tam giác rỗng = kế thừa)
5. **Code khung** 10–20 dòng
6. **Unit test** theo AAA
7. **Ví dụ trong .NET**
8. **Ưu / nhược / khi nào không dùng**
