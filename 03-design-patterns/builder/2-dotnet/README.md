# Builder trong .NET

- `StringBuilder` (`Append` → `ToString()`), `UriBuilder` (`.Uri`).
- `WebApplicationBuilder` (`Services`, `Configuration` → `Build()`).
- `ConfigurationBuilder` (`AddJsonFile`, `AddEnvironmentVariables` → `Build()`).
- EF Core `ModelBuilder`.

Ví dụ: `DbConnectionStringBuilder` tự bọc ngoặc kép cho ký tự đặc biệt, việc mà tự nối chuỗi rất dễ quên.

```csharp
var builder = new DbConnectionStringBuilder { ["Server"] = "db", ["Password"] = "a;b" };
builder.ConnectionString; // Server=db;Password="a;b"
```

Test cho các ví dụ: [`DotNetBuilderTests.cs`](DotNetBuilderTests.cs)
