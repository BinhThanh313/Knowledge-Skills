# Decorator trong .NET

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

Test cho các ví dụ: [`DotNetDecoratorTests.cs`](DotNetDecoratorTests.cs)
