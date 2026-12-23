# Decorator: ví dụ thực tế

## Vấn đề

Muốn thêm cache, log, retry cho `ProductRepository`. Sửa class gốc vi phạm SRP/OCP; dùng kế thừa gây bùng nổ lớp con (`CachedRepo`, `LoggedRepo`, `CachedLoggedRepo`...). Ví dụ đời thực: cà phê đen thêm sữa, đường, kem.

![Cà phê thêm sữa, kem và các repository bọc lồng nhau](decorator.svg)

| Vai trò | Đời thực | Trong code |
| --- | --- | --- |
| Component | "Đồ uống" | `IProductRepository` |
| Concrete Component | Cà phê đen | `InMemoryProductRepository` |
| Decorator | Sữa, kem | `CachedProductRepository`, `LoggingProductRepository` |

## Sơ đồ

```mermaid
classDiagram
    class IProductRepository {
        <<interface>>
        +GetById(int id) Product
    }
    IProductRepository <|.. InMemoryProductRepository
    IProductRepository <|.. CachedProductRepository
    IProductRepository <|.. LoggingProductRepository
    CachedProductRepository o--> IProductRepository : bọc
    LoggingProductRepository o--> IProductRepository : bọc
```

Decorator vừa implement interface vừa giữ tham chiếu tới interface đó.

## Code

```csharp
public sealed class CachedProductRepository(IProductRepository inner) : IProductRepository
{
    private readonly Dictionary<int, Product> _cache = [];

    public Product? GetById(int id)
    {
        if (_cache.TryGetValue(id, out var cached)) return cached;

        var product = inner.GetById(id);
        // Không cache kết quả null, để sản phẩm thêm sau này vẫn tìm thấy.
        if (product is not null) _cache[id] = product;
        return product;
    }
}

public sealed class LoggingProductRepository(IProductRepository inner, Action<string> log) : IProductRepository
{
    public Product? GetById(int id)
    {
        var stopwatch = Stopwatch.StartNew();
        var product = inner.GetById(id);
        log($"GetById({id}) {stopwatch.ElapsedMilliseconds}ms");
        return product;
    }
}

IProductRepository repository =
    new LoggingProductRepository(new CachedProductRepository(new InMemoryProductRepository(products)), log);
```

Code chạy được: [`ProductRepositories.cs`](ProductRepositories.cs)

## Unit test

Test từng decorator với object gốc giả, và test thứ tự bọc vì nó đổi kết quả.

```csharp
[Fact]
public void GetById_CachedSameIdTwice_CallsInnerOnce()
{
    var inner = new CountingRepository(Pen);
    var repository = new CachedProductRepository(inner);

    Assert.Same(Pen, repository.GetById(1));
    Assert.Same(Pen, repository.GetById(1));

    Assert.Equal(1, inner.Calls);
}

[Fact]
public void GetById_LoggingInsideCache_LogsOnlyCacheMisses()
{
    var logs = new List<string>();
    var repository = new CachedProductRepository(
        new LoggingProductRepository(new InMemoryProductRepository([Pen]), logs.Add));

    repository.GetById(1);
    repository.GetById(1);

    Assert.Single(logs);
}
```

Test đầy đủ: [`ProductRepositoryTests.cs`](ProductRepositoryTests.cs). Chạy riêng phần này (từ thư mục `03-design-patterns`):

```bash
dotnet test --filter "FullyQualifiedName~Tests.Decorator"
```
