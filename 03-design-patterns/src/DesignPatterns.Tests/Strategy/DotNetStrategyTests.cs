using System.Text.Json;
using DesignPatterns.Strategy;

namespace DesignPatterns.Tests.Strategy;

/// <summary>Strategy có sẵn trong .NET: thuật toán được truyền vào từ ngoài.</summary>
public class DotNetStrategyTests
{
    private sealed class ByWeight : IComparer<Order>
    {
        public int Compare(Order? x, Order? y) => Nullable.Compare(x?.WeightKg, y?.WeightKg);
    }

    [Fact]
    public void Sort_CustomComparer_UsesItsOrdering()
    {
        var heavy = new Order(Subtotal: 1, WeightKg: 9);
        var light = new Order(Subtotal: 2, WeightKg: 3);
        var orders = new List<Order> { heavy, light };

        orders.Sort(new ByWeight());

        Assert.Equal([light, heavy], orders);
    }

    [Fact]
    public void Serialize_SwappedNamingPolicy_ChangesPropertyNames()
    {
        var order = new { WeightKg = 2 };
        Assert.Equal("""{"weightKg":2}""", Serialize(order, JsonNamingPolicy.CamelCase));
        Assert.Equal("""{"weight_kg":2}""", Serialize(order, JsonNamingPolicy.SnakeCaseLower));
    }

    private static string Serialize(object value, JsonNamingPolicy policy) =>
        JsonSerializer.Serialize(value, new JsonSerializerOptions { PropertyNamingPolicy = policy });
}
