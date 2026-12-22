# Decorator

Nhóm: Structural. Ý định: gắn thêm hành vi cho object lúc chạy bằng cách bọc nó trong object cùng interface.

## Vấn đề
Muốn thêm cache, log, retry cho `ProductRepository`. Sửa class gốc vi phạm SRP/OCP; dùng kế thừa gây bùng nổ lớp con (`CachedRepo`, `LoggedRepo`, `CachedLoggedRepo`...). Ví dụ đời thực: cà phê đen thêm sữa, đường, kem.

## Sơ đồ

```mermaid
classDiagram
    class IProductRepository {
        <<interface>>
        +GetById(int id) Product
    }
    IProductRepository <|.. SqlProductRepository
    IProductRepository <|.. CachedProductRepository
    IProductRepository <|.. LoggingProductRepository
    CachedProductRepository o--> IProductRepository : bọc
    LoggingProductRepository o--> IProductRepository : bọc
```

Decorator vừa implement interface vừa giữ tham chiếu tới interface đó.

## Code

```csharp
public interface IProductRepository { Product? GetById(int id); }
public class CachedProductRepository(IProductRepository inner) : IProductRepository {
    private readonly Dictionary<int, Product?> _cache = new();
    public Product? GetById(int id) => _cache.TryGetValue(id, out var hit) ? hit : _cache[id] = inner.GetById(id);
}
public class LoggingProductRepository(IProductRepository inner, ILogger log) : IProductRepository {
    public Product? GetById(int id) {
        var sw = Stopwatch.StartNew();
        var result = inner.GetById(id);
        log.LogInformation("GetById({Id}) {Ms}ms", id, sw.ElapsedMilliseconds);
        return result;
    }
}
IProductRepository repo = new LoggingProductRepository(new CachedProductRepository(new SqlProductRepository()), log);
```

## Unit test

```csharp
private class CountingRepo : IProductRepository {
    public int Calls { get; private set; }
    public Product? GetById(int id) { Calls++; return new Product(id, "Pen"); }
}
[Fact]
public void Cache_CallsInnerOnce_ForSameId() {
    var inner = new CountingRepo();
    var repo = new CachedProductRepository(inner);
    repo.GetById(1); repo.GetById(1);
    Assert.Equal(1, inner.Calls);
}
```

## Ưu / nhược

| Ưu | Nhược |
| --- | --- |
| Thêm hành vi không sửa class gốc (OCP), mỗi lớp 1 trách nhiệm (SRP) | Nhiều object nhỏ, khó debug |
| Kết hợp linh hoạt lúc chạy, tránh bùng nổ lớp con | Thứ tự bọc ảnh hưởng kết quả; interface lớn phải forward nhiều hàm |

Không dùng khi: chỉ cần một biến thể hành vi cố định hoặc cần đổi interface (dùng Adapter).
Dễ nhầm: Adapter đổi interface; Proxy kiểm soát truy cập; Chain có thể dừng chuỗi còn Decorator thường luôn gọi `inner`.

## Trong .NET
- `Stream`: `FileStream` bọc bởi `GZipStream`, `BufferedStream`, `CryptoStream`.
- `DelegatingHandler` cho `HttpClientHandler`.
- DI với thư viện Scrutor: `services.Decorate<IProductRepository, CachedProductRepository>()`.

## Bài tập
Hệ thống tính giá đồ uống (`IBeverage` gồm `Description` và `Cost()`):
- Gốc: `MilkTea` (30.000đ), `Coffee` (25.000đ). Topping: `Pearl` (+5.000đ), `CheeseFoam` (+10.000đ), `ExtraShot` (+8.000đ, chỉ cho Coffee, sai thì ném lỗi).
- `SizeL` tăng 20% tổng giá hiện tại; tối đa 3 topping mỗi ly.
- Viết unit test mọi quy tắc và chứng minh `SizeL(Pearl(MilkTea))` khác `Pearl(SizeL(MilkTea))`.
