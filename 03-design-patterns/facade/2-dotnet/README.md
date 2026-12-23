# Facade trong .NET

- `File.ReadAllText` / `WriteAllText` (che `FileStream`, `StreamReader`).
- `HttpClient` (socket, DNS, TLS, connection pool), `WebApplication.CreateBuilder`.
- `DbContext` (change tracking, sinh SQL, kết nối, transaction).

Ví dụ: `File.ReadAllText(path)` thay cho các bước sau.

```csharp
private static string ReadManually(string path)
{
    using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
    using var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
    return reader.ReadToEnd();
}
```

`JsonSerializer.Serialize` cũng là facade, che `Utf8JsonWriter` và bộ đệm byte.

Test cho các ví dụ: [`DotNetFacadeTests.cs`](DotNetFacadeTests.cs)
