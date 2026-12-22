# Decorator

**Nhóm:** Structural · **Ý định:** **Gắn thêm hành vi** cho một object **lúc chạy** bằng cách **bọc** nó trong object khác **cùng interface**, thay vì tạo lớp con.

[← Danh sách pattern](README.md)

---

## Output 1: Ví dụ thực tế, code mẫu, unit test

### Vấn đề

`ProductRepository` lấy dữ liệu từ DB. Giờ cần thêm: **cache**, **log thời gian chạy**, **retry khi lỗi**, và tùy môi trường mà bật/tắt từng cái.

- Sửa thẳng vào repository → class phình to, vi phạm SRP/OCP.
- Dùng kế thừa → bùng nổ lớp con: `CachedRepo`, `LoggedRepo`, `CachedLoggedRepo`, `CachedLoggedRetryRepo`…

### Ví dụ đời thực

**Gọi cà phê:** cà phê đen → thêm sữa → thêm đường → thêm kem. Mỗi lần "thêm" là một lớp bọc, vẫn là "cà phê", giá cộng dồn. Kết hợp tùy ý, không cần class `CaPheSuaDuongKem`.

### Sơ đồ

```mermaid
classDiagram
    class IProductRepository {
        <<interface>>
        +GetById(int id) Product
    }
    class SqlProductRepository
    class CachedProductRepository {
        -IProductRepository inner
        -Dictionary cache
    }
    class LoggingProductRepository {
        -IProductRepository inner
    }
    IProductRepository <|.. SqlProductRepository
    IProductRepository <|.. CachedProductRepository
    IProductRepository <|.. LoggingProductRepository
    CachedProductRepository o--> IProductRepository : bọc
    LoggingProductRepository o--> IProductRepository : bọc
```

```mermaid
flowchart LR
    C[Client] --> L[Logging] --> Ca[Cache] --> S[(SqlRepository)]
```

**Điểm mấu chốt khi vẽ:** decorator **vừa implement** interface **vừa giữ một tham chiếu** tới interface đó.

### Code mẫu

```csharp
public interface IProductRepository { Product? GetById(int id); }

public class SqlProductRepository : IProductRepository
{
    public Product? GetById(int id) { /* truy vấn DB */ return new Product(id, "Pen"); }
}

public class CachedProductRepository(IProductRepository inner) : IProductRepository
{
    private readonly Dictionary<int, Product?> _cache = new();

    public Product? GetById(int id)
    {
        if (_cache.TryGetValue(id, out var cached)) return cached;
        var product = inner.GetById(id);        // gọi object được bọc
        _cache[id] = product;
        return product;
    }
}

public class LoggingProductRepository(IProductRepository inner, ILogger logger) : IProductRepository
{
    public Product? GetById(int id)
    {
        var sw = Stopwatch.StartNew();
        var result = inner.GetById(id);
        logger.LogInformation("GetById({Id}) mất {Ms}ms", id, sw.ElapsedMilliseconds);
        return result;
    }
}

// Lắp ghép tùy ý: thứ tự bọc quyết định thứ tự chạy
IProductRepository repo =
    new LoggingProductRepository(
        new CachedProductRepository(
            new SqlProductRepository()), logger);
```

### Unit test

```csharp
private class CountingRepository : IProductRepository
{
    public int Calls { get; private set; }
    public Product? GetById(int id) { Calls++; return new Product(id, "Pen"); }
}

[Fact]
public void Cache_CallsInnerOnlyOnce_ForSameId()
{
    var inner = new CountingRepository();               // Arrange
    var repo = new CachedProductRepository(inner);

    repo.GetById(1);                                    // Act
    repo.GetById(1);

    Assert.Equal(1, inner.Calls);                       // Assert
}

[Fact]
public void Cache_ReturnsSameResultAsInner()
{
    var repo = new CachedProductRepository(new CountingRepository());
    Assert.Equal("Pen", repo.GetById(5)!.Name);
}
```

Mỗi decorator được test **riêng lẻ** với một inner giả. Đây là lợi thế lớn so với nhồi mọi thứ vào một class.

### Ưu / nhược

| Ưu | Nhược |
|----|-------|
| Thêm hành vi không sửa class gốc (OCP) | Nhiều object nhỏ, khó debug chuỗi bọc |
| Mỗi decorator một trách nhiệm (SRP) | **Thứ tự bọc** ảnh hưởng kết quả |
| Kết hợp linh hoạt lúc chạy, tránh bùng nổ lớp con | Interface lớn → decorator phải chuyển tiếp mọi hàm |

**Phân biệt:**
- **Decorator vs Adapter:** Decorator **giữ nguyên** interface; Adapter **đổi** interface.
- **Decorator vs Proxy:** cấu trúc giống nhau; Proxy **kiểm soát truy cập** (lazy load, phân quyền), Decorator **thêm hành vi**.
- **Decorator vs Chain of Responsibility:** Decorator thường **luôn gọi** inner; Chain có thể **dừng**.

---

## Output 2: Ví dụ trong .NET

| Nơi dùng | Object gốc | Decorator |
|----------|------------|-----------|
| **Stream** | `FileStream`, `MemoryStream`, `NetworkStream` | `BufferedStream`, `GZipStream`, `CryptoStream` |
| HttpClient | `HttpClientHandler` | `DelegatingHandler` (retry, log, thêm header) |
| DI với thư viện Scrutor | Service bất kỳ | `services.Decorate<IService, CachedService>()` |

**Stream: ví dụ kinh điển nhất**

```csharp
using var file = File.Create("data.gz");                      // object gốc: ghi byte ra file
using var gzip = new GZipStream(file, CompressionLevel.Optimal); // bọc: nén
using var buffered = new BufferedStream(gzip);                // bọc: đệm
using var writer = new StreamWriter(buffered);                // adapter: string → byte

writer.Write("Hello");   // dữ liệu đi qua: đệm → nén → file
```

Tất cả đều là `Stream`, nên lắp theo thứ tự nào cũng được.

**Scrutor**

```csharp
builder.Services.AddScoped<IProductRepository, SqlProductRepository>();
builder.Services.Decorate<IProductRepository, CachedProductRepository>();
builder.Services.Decorate<IProductRepository, LoggingProductRepository>();
```

---

## Output 3: Bài tập nâng cao

**Đề:** Hệ thống **tính giá đồ uống** quán trà sữa.

**Yêu cầu:**
- [ ] `IBeverage` có `Description` và `Cost()`.
- [ ] Đồ uống gốc: `MilkTea` (30.000đ), `Coffee` (25.000đ).
- [ ] Topping (decorator): `Pearl` (+5.000đ), `CheeseFoam` (+10.000đ), `ExtraShot` (+8.000đ, **chỉ áp dụng cho Coffee**, áp cho trà sữa thì ném lỗi).
- [ ] `Description` nối chuỗi: `"Trà sữa + Trân châu + Kem phô mai"`.
- [ ] Decorator `SizeL`: tăng **20% tổng giá hiện tại**. Chứng minh bằng test rằng `SizeL(Pearl(MilkTea))` ≠ `Pearl(SizeL(MilkTea))` và giải thích.
- [ ] Giới hạn tối đa 3 topping trên một ly.
- [ ] Unit test cho mọi quy tắc.

<details><summary>Gợi ý</summary>

Để kiểm tra "chỉ cho Coffee" và "tối đa 3 topping", decorator cần biết đồ uống gốc và số topping. Có thể thêm `IBeverage.Base` và `IBeverage.ToppingCount`, decorator chuyển tiếp từ `inner`.
</details>
