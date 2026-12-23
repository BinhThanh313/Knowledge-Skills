# Strategy trong .NET

- `IComparer<T>` (`List<T>.Sort`, `OrderBy`), `IEqualityComparer<T>` (`Dictionary`, `HashSet`).
- `JsonNamingPolicy` (`JsonSerializer`), `IAuthenticationHandler` (ASP.NET Core).
- DI với .NET 8 keyed services: `AddKeyedSingleton<IShippingStrategy, ExpressShipping>("express")`.

Ví dụ: `List<T>.Sort` giữ thuật toán sắp xếp, còn cách so sánh là strategy truyền vào.

```csharp
private sealed class ByWeight : IComparer<Order>
{
    public int Compare(Order? x, Order? y) => Nullable.Compare(x?.WeightKg, y?.WeightKg);
}

orders.Sort(new ByWeight());
```

Đổi `JsonNamingPolicy` thì cùng một object ra `weightKg` hoặc `weight_kg` mà không sửa class.

Test cho các ví dụ: [`DotNetStrategyTests.cs`](DotNetStrategyTests.cs)
