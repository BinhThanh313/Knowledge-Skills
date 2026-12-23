# Design Patterns

## Creational (khởi tạo)
- Factory Method
  - Giao việc tạo object cho lớp con hoặc hàm riêng
  - Đời thực: gọi món, bếp quyết định cách nấu
  - .NET: `ILoggerFactory`, `IHttpClientFactory`
  - Không dùng khi chỉ có một implementation
- Builder
  - Tạo object phức tạp từng bước, chốt bằng `Build()`
  - Đời thực: gọi bánh mì chọn từng lớp
  - .NET: `StringBuilder`, `WebApplicationBuilder`
  - Không dùng khi object đơn giản
- Singleton
  - Một class chỉ có một instance
  - Đời thực: một quốc gia một chính phủ
  - .NET: `AddSingleton`, `Lazy<T>`
  - Không tự viết khi đã có DI container

## Structural (cấu trúc)
- Adapter
  - Đổi interface này sang interface client cần
  - Đời thực: cục chuyển ổ cắm
  - .NET: `StreamReader`
  - Không dùng khi sửa được class gốc
- Decorator
  - Bọc object cùng interface để thêm hành vi
  - Đời thực: cà phê thêm sữa, kem
  - .NET: `GZipStream`, `BufferedStream`
  - Không dùng khi chỉ cần một biến thể cố định
- Facade
  - Một interface đơn giản cho cả hệ thống con
  - Đời thực: nút "Xem phim" trên remote
  - .NET: `HttpClient`, `File.ReadAllText`
  - Không dùng khi chỉ bọc một class mà không đơn giản hóa gì

## Behavioral (hành vi)
- Strategy
  - Đóng gói thuật toán để đổi lúc chạy
  - Đời thực: Google Maps chọn ô tô/xe máy
  - .NET: `IComparer<T>`, `JsonNamingPolicy`
  - Không dùng khi chỉ có 2 nhánh cố định
- Observer
  - Đổi trạng thái thì tự báo cho mọi bên đăng ký
  - Đời thực: đăng ký kênh YouTube
  - .NET: `event`, `IObservable<T>`
  - Không dùng khi cần thứ tự nghiêm ngặt
- Chain of Responsibility
  - Chuyển request qua chuỗi handler, ai xử lý được thì nhận
  - Đời thực: tổng đài chuyển cấp
  - .NET: Middleware pipeline
  - Không dùng khi chỉ có 1-2 nhánh cố định
- Template Method
  - Lớp cha giữ khung, lớp con điền bước
  - Đời thực: công thức pha đồ uống
  - .NET: `BackgroundService`
  - Không dùng khi cần đổi thuật toán lúc chạy

## Cặp dễ nhầm
- Strategy vs Template Method
  - Strategy: composition, đổi lúc chạy
  - Template Method: kế thừa, cố định lúc biên dịch
- Decorator vs Adapter
  - Decorator: giữ interface, thêm hành vi
  - Adapter: đổi interface
- Adapter vs Facade
  - Adapter: làm khớp một class
  - Facade: đơn giản hóa cả hệ thống con
- Decorator vs Chain of Responsibility
  - Decorator: chạy hết các lớp bọc
  - Chain: có thể dừng giữa chuỗi
- Factory Method vs Builder
  - Factory Method: một bước, chọn loại object
  - Builder: nhiều bước, tạo một object
