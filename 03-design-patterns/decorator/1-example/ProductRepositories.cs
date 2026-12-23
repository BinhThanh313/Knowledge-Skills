using System.Diagnostics;

namespace DesignPatterns.Decorator;

public sealed record Product(int Id, string Name);

public interface IProductRepository
{
    /// <summary>Trả null khi không có sản phẩm.</summary>
    Product? GetById(int id);
}

/// <summary>Object gốc. Dự án thật sẽ đọc từ database.</summary>
public sealed class InMemoryProductRepository(IEnumerable<Product> products) : IProductRepository
{
    private readonly Dictionary<int, Product> _products = products.ToDictionary(product => product.Id);

    public Product? GetById(int id) => _products.GetValueOrDefault(id);
}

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
