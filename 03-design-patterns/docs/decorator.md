# Decorator

Nhóm: Structural. Ý định: gắn thêm hành vi cho object lúc chạy bằng cách bọc nó trong object cùng interface.

## Vấn đề
Muốn thêm cache, log, retry cho `ProductRepository`. Sửa class gốc vi phạm SRP/OCP; dùng kế thừa gây bùng nổ lớp con (`CachedRepo`, `LoggedRepo`, `CachedLoggedRepo`...). Ví dụ đời thực: cà phê đen thêm sữa, đường, kem.

![Cà phê thêm sữa, kem và các repository bọc lồng nhau](images/decorator.svg)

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

Code chạy được: [`Decorator/ProductRepositories.cs`](../src/DesignPatterns/Decorator/ProductRepositories.cs)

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

Test đầy đủ: [`Decorator/ProductRepositoryTests.cs`](../src/DesignPatterns.Tests/Decorator/ProductRepositoryTests.cs). Chạy riêng phần này (từ thư mục `03-design-patterns`):

```bash
dotnet test src/DesignPatterns.sln --filter "FullyQualifiedName~Tests.Decorator"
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

Ví dụ: `WriteText` chỉ biết `Stream`. Bọc thêm nén và bộ đệm mà không sửa hàm này.

```csharp
private static void WriteText(Stream stream)
{
    using (stream) stream.Write(Encoding.UTF8.GetBytes(Text));
}

WriteText(new MemoryStream());                                                              // ghi thường
WriteText(new BufferedStream(new GZipStream(compressed, CompressionMode.Compress)));        // đệm + nén
```

Test cho các ví dụ: [`Decorator/DotNetDecoratorTests.cs`](../src/DesignPatterns.Tests/Decorator/DotNetDecoratorTests.cs)

## Bài tập nâng cao
Hệ thống tính giá đồ uống (`IBeverage` gồm `Description` và `Cost()`):
- Gốc: `MilkTea` (30.000đ), `Coffee` (25.000đ). Topping: `Pearl` (+5.000đ), `CheeseFoam` (+10.000đ), `ExtraShot` (+8.000đ, chỉ cho Coffee, sai thì ném lỗi).
- `SizeL` tăng 20% tổng giá hiện tại; tối đa 3 topping mỗi ly.
- Viết unit test mọi quy tắc và chứng minh `SizeL(Pearl(MilkTea))` khác `Pearl(SizeL(MilkTea))`.

Được thêm thuộc tính vào `IBeverage` nếu cần để kiểm tra quy tắc topping.

<details>
<summary>Lời giải</summary>

- Code: [`Decorator/Beverages.cs`](../src/DesignPatterns/Decorator/Beverages.cs)
- Test: [`Decorator/BeverageTests.cs`](../src/DesignPatterns.Tests/Decorator/BeverageTests.cs)

```csharp
public abstract class Topping : IBeverage
{
    public const int MaxToppings = 3;

    private readonly IBeverage _inner;
    private readonly string _name;
    private readonly decimal _price;

    protected Topping(IBeverage inner, string name, decimal price)
    {
        if (inner.ToppingCount >= MaxToppings)
            throw new InvalidOperationException($"Mỗi ly tối đa {MaxToppings} topping.");

        (_inner, _name, _price) = (inner, name, price);
    }

    public string Description => $"{_inner.Description} + {_name}";
    public int ToppingCount => _inner.ToppingCount + 1;
    public bool AllowsExtraShot => _inner.AllowsExtraShot;
    public decimal Cost() => _inner.Cost() + _price;
}

public sealed class Pearl(IBeverage inner) : Topping(inner, "trân châu", 5_000m);
```

Điểm cần chú ý:
- Quy tắc chung (cộng tiền, tối đa 3 topping) nằm ở `Topping`, mỗi topping chỉ còn một dòng.
- `IBeverage` có thêm `ToppingCount` và `AllowsExtraShot`. Nếu kiểm tra bằng `inner is Coffee` thì sẽ sai ngay khi ly cà phê đã được bọc một lớp khác.
- `SizeL` tăng 20% trên những gì nó bọc: `SizeL(Pearl(MilkTea))` = 42.000đ, `Pearl(SizeL(MilkTea))` = 41.000đ.

</details>
