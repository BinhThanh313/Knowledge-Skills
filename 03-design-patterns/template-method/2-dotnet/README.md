# Template Method trong .NET

- `BackgroundService`: override `ExecuteAsync`.
- `DbContext`: hook `OnModelCreating`, `OnConfiguring`.
- `JsonConverter<T>` (`Read`, `Write`); MVC filters (`OnActionExecuting`, `OnActionExecuted`).

Ví dụ: `Collection<T>` giữ khung `Add`/`Insert` và gọi bước `InsertItem` của lớp con.

```csharp
public sealed class NonBlankStrings : Collection<string>
{
    protected override void InsertItem(int index, string item)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(item);
        base.InsertItem(index, item);
    }
}
```

`VietnameseDateConverter` trong cùng file kế thừa `JsonConverter<DateOnly>` để đọc và ghi ngày dạng `dd/MM/yyyy`.

Code: [`DotNetHooks.cs`](DotNetHooks.cs)

Test cho các ví dụ: [`DotNetTemplateMethodTests.cs`](DotNetTemplateMethodTests.cs)
