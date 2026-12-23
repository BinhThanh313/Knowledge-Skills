using DesignPatterns.Decorator;

namespace DesignPatterns.Tests.Decorator;

public class ProductRepositoryDecoratorTests
{
    private static readonly Product Pen = new(1, "Bút");

    /// <summary>Object gốc giả: đếm số lần bị gọi.</summary>
    private sealed class CountingRepository(Product? product) : IProductRepository
    {
        public int Calls { get; private set; }

        public Product? GetById(int id)
        {
            Calls++;
            return product;
        }
    }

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
    public void GetById_CachedMissingProduct_AsksInnerAgain()
    {
        var inner = new CountingRepository(product: null);
        var repository = new CachedProductRepository(inner);

        Assert.Null(repository.GetById(1));
        Assert.Null(repository.GetById(1));

        Assert.Equal(2, inner.Calls);
    }

    [Fact]
    public void GetById_Logging_ReturnsInnerResultAndLogs()
    {
        var logs = new List<string>();
        var repository = new LoggingProductRepository(new CountingRepository(Pen), logs.Add);

        Assert.Same(Pen, repository.GetById(1));

        Assert.StartsWith("GetById(1)", Assert.Single(logs));
    }

    [Fact]
    public void GetById_LoggingOutsideCache_LogsEveryCall()
    {
        var logs = new List<string>();
        var inner = new CountingRepository(Pen);
        var repository = new LoggingProductRepository(new CachedProductRepository(inner), logs.Add);

        repository.GetById(1);
        repository.GetById(1);

        Assert.Equal(2, logs.Count);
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
}
