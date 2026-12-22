# Singleton

Nhóm: Creational. Ý định: đảm bảo một class chỉ có một instance và cung cấp điểm truy cập toàn cục.

## Vấn đề
Tài nguyên dùng chung (cấu hình, cache, pool) tạo nhiều bản sẽ tốn tài nguyên và lệch dữ liệu. Ví dụ đời thực: một quốc gia chỉ có một chính phủ chính thức.

```csharp
// Ngây thơ: không an toàn đa luồng (2 thread cùng qua null check sẽ tạo 2 instance)
public class AppConfig {
    private static AppConfig? _instance;
    private AppConfig() { }
    public static AppConfig Instance => _instance ??= new AppConfig();
}
```

## Sơ đồ

```mermaid
classDiagram
    class AppConfig {
        -static Lazy~AppConfig~ _instance
        -AppConfig()
        +static Instance AppConfig
    }
    AppConfig --> AppConfig : _instance
```

Ba yếu tố bắt buộc: constructor `private`, field `static` giữ instance, property/method `static` truy cập. Dùng `sealed` để chặn lớp con.

## Code

```csharp
// Cách 1: Lazy<T> (khuyên dùng, thread-safe)
public sealed class AppConfig {
    private static readonly Lazy<AppConfig> _instance = new(() => new AppConfig());
    public static AppConfig Instance => _instance.Value;
    private AppConfig() { }
}
// Cách 2: Double-checked locking
public sealed class AppConfigDcl {
    private static volatile AppConfigDcl? _instance;
    private static readonly object _lock = new();
    private AppConfigDcl() { }
    public static AppConfigDcl Instance {
        get { if (_instance == null) lock (_lock) { _instance ??= new AppConfigDcl(); } return _instance; }
    }
}
```

## Unit test

```csharp
[Fact] public void Instance_AlwaysReturnsSameObject() => Assert.Same(AppConfig.Instance, AppConfig.Instance);
[Fact] public async Task Instance_IsSameAcrossThreads() {
    var items = await Task.WhenAll(Enumerable.Range(0, 100).Select(_ => Task.Run(() => AppConfig.Instance)));
    Assert.Single(items.Distinct());
}
```

## Ưu / nhược

| Ưu | Nhược |
| --- | --- |
| Đảm bảo duy nhất một instance, khởi tạo lười | Trạng thái toàn cục: khó test (vi phạm Independent), ẩn dependency (DIP) |
| Truy cập tiện | Vi phạm SRP; phải xử lý đa luồng |

Không dùng khi: có thể dùng DI container (`AddSingleton`). Tự viết Singleton dễ thành anti-pattern.

## Trong .NET
- DI lifetimes: `AddSingleton` (1 instance cả app: cache, `HttpClient`), `AddScoped` (1/request: `DbContext`), `AddTransient` (mới mỗi lần).
- `Lazy<T>`, `ArrayPool<T>.Shared`, `StringComparer.Ordinal`.
- Captive dependency: Singleton giữ Scoped (`DbContext`) gây lỗi đa luồng.

## Bài tập
So sánh bộ đếm request toàn cục theo hai cách: (A) Singleton `Lazy<T>`, (B) `IRequestCounter` đăng ký `AddSingleton`.
- `Increment()` phải thread-safe (dùng `Interlocked.Increment`).
- Test 1.000 task gọi song song ra `Count == 1000`.
- Viết test cho `ReportService` dùng cả hai cách và kết luận vì sao nên chọn cách B.
