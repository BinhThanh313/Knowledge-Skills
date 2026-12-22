# Singleton

**Nhóm:** Creational · **Ý định:** Đảm bảo một class **chỉ có một instance duy nhất** và cung cấp **một điểm truy cập toàn cục** tới nó.

[← Danh sách pattern](README.md)

---

## Output 1: Ví dụ thực tế, code mẫu, unit test

### Vấn đề

Một số tài nguyên chỉ nên có một: cấu hình ứng dụng, bộ đệm (cache) dùng chung, connection pool. Tạo nhiều instance → tốn tài nguyên, dữ liệu không nhất quán (mỗi instance giữ một bản cache khác nhau).

### Ví dụ đời thực

**Một quốc gia chỉ có một chính phủ chính thức.** Ai cần làm việc với chính phủ đều làm việc với cùng một chính phủ đó.

### Sơ đồ

```mermaid
classDiagram
    class AppConfig {
        -static Lazy~AppConfig~ _instance
        -AppConfig()
        +static Instance AppConfig
        +Get(string key) string
    }
    AppConfig --> AppConfig : _instance
```

Ba điểm bắt buộc khi vẽ / viết: **constructor `private`**, **field `static`** giữ instance, **property/method `static`** để lấy instance.

### Code mẫu

**❌ Cách ngây thơ: không an toàn đa luồng**

```csharp
public class AppConfig
{
    private static AppConfig? _instance;
    private AppConfig() { }

    public static AppConfig Instance
    {
        get
        {
            if (_instance == null)              // 2 thread cùng vào đây
                _instance = new AppConfig();    // → tạo ra 2 instance
            return _instance;
        }
    }
}
```

**✅ Cách 1: `Lazy<T>` (khuyên dùng): thread-safe, khởi tạo khi cần**

```csharp
public sealed class AppConfig
{
    private static readonly Lazy<AppConfig> _instance = new(() => new AppConfig());
    public static AppConfig Instance => _instance.Value;

    private readonly Dictionary<string, string> _settings = new();
    private AppConfig() { _settings["Currency"] = "VND"; }

    public string Get(string key) => _settings[key];
}
```

**✅ Cách 2: Double-checked locking (hay bị hỏi để giải thích)**

```csharp
public sealed class AppConfig
{
    private static volatile AppConfig? _instance;
    private static readonly object _lock = new();
    private AppConfig() { }

    public static AppConfig Instance
    {
        get
        {
            if (_instance == null)                 // kiểm tra 1: tránh lock khi đã có
            {
                lock (_lock)
                {
                    if (_instance == null)         // kiểm tra 2: thread khác có thể đã tạo
                        _instance = new AppConfig();
                }
            }
            return _instance;
        }
    }
}
```

`sealed`: chặn kế thừa (lớp con có thể tạo thêm instance).

### Unit test

```csharp
[Fact]
public void Instance_AlwaysReturnsSameObject()
{
    var a = AppConfig.Instance;
    var b = AppConfig.Instance;
    Assert.Same(a, b);
}

[Fact]
public async Task Instance_IsSameAcrossThreads()
{
    var tasks = Enumerable.Range(0, 100).Select(_ => Task.Run(() => AppConfig.Instance));
    var instances = await Task.WhenAll(tasks);
    Assert.Single(instances.Distinct());
}
```

> **Vấn đề khi test:** Singleton cổ điển là **trạng thái toàn cục**: test này sửa dữ liệu thì test khác bị ảnh hưởng (vi phạm *Independent* trong F.I.R.S.T), và không thay được bằng bản giả. Đây là lý do Singleton thường bị gọi là **anti-pattern**.

### Ưu / nhược

| Ưu | Nhược |
|----|-------|
| Đảm bảo một instance | Trạng thái toàn cục → khó test, khó đoán |
| Khởi tạo lười (lazy) tiết kiệm tài nguyên | Ẩn dependency (class gọi `X.Instance` bên trong) → vi phạm DIP |
| Truy cập dễ dàng | Phải xử lý đa luồng cẩn thận |
| | Vi phạm SRP (vừa làm nghiệp vụ vừa quản lý vòng đời) |

**Cách làm hiện đại:** Không tự viết Singleton; để **DI container** quản lý vòng đời với `AddSingleton`. Class vẫn là class bình thường, có constructor public, nhận dependency qua constructor → dễ test.

---

## Output 2: Ví dụ trong .NET

| Nơi dùng | Ghi chú |
|----------|---------|
| `services.AddSingleton<T>()` | DI container giữ một instance cho cả ứng dụng (cách được khuyên dùng) |
| `Lazy<T>` | Công cụ chuẩn để viết singleton thread-safe |
| `ArrayPool<T>.Shared` | Một pool mảng dùng chung toàn ứng dụng |
| `StringComparer.Ordinal`, `EqualityComparer<T>.Default` | Instance tĩnh dùng chung, không cần tạo mới |
| `HttpClient` | Nên **dùng lại** (một instance hoặc qua `IHttpClientFactory`), tạo mới mỗi request có thể cạn socket |

**Vòng đời trong DI: rất hay bị hỏi**

| Lifetime | Số instance | Ví dụ dùng |
|----------|-------------|------------|
| `AddSingleton` | **Một** cho cả ứng dụng | Cache, cấu hình, `HttpClient` |
| `AddScoped` | Một cho **mỗi HTTP request** | `DbContext`, repository |
| `AddTransient` | **Mới mỗi lần** được yêu cầu | Service nhẹ, không trạng thái |

```csharp
builder.Services.AddSingleton<IMemoryCacheService, MemoryCacheService>();

public class ProductService(IMemoryCacheService cache)   // nhận qua constructor, dễ thay bằng fake
{
    public Product Get(int id) => cache.GetOrAdd(id, LoadFromDb);
}
```

> **Lỗi kinh điển (captive dependency):** Singleton phụ thuộc vào service Scoped (vd. `DbContext`) → `DbContext` bị giữ sống mãi, dùng chung giữa các request → lỗi đa luồng. ASP.NET Core báo lỗi này khi chạy ở môi trường Development.

---

## Output 3: Bài tập nâng cao

**Đề:** **Bộ đếm request toàn cục** và so sánh hai cách làm.

**Yêu cầu:**
- [ ] Cách A: `RequestCounter` singleton cổ điển (`Lazy<T>`), có `Increment()` và `Count`.
- [ ] Cách B: `IRequestCounter` + `RequestCounter` thường, đăng ký `AddSingleton`.
- [ ] `Increment()` phải **thread-safe** (gợi ý: `Interlocked.Increment`).
- [ ] Unit test: 1.000 task gọi `Increment` song song → `Count == 1000`.
- [ ] Viết test cho một `ReportService` dùng bộ đếm, ở cả hai cách. Cách nào test được bằng fake? Cách nào các test ảnh hưởng lẫn nhau?
- [ ] Viết một đoạn ngắn (5–7 câu) kết luận vì sao nên dùng cách B.
