# Factory Method trong .NET

- `ILoggerFactory.CreateLogger`, `IHttpClientFactory.CreateClient`, `IServiceProvider.GetService<T>()`.
- `DbProviderFactory` (Abstract Factory: `CreateConnection`, `CreateCommand`).

Ví dụ: `SymmetricAlgorithm.CreateEncryptor()` là factory method đúng kiểu GoF. Hàm dưới chạy được với `Aes`, `TripleDES`... mà không biết class cụ thể.

```csharp
private static byte[] EncryptThenDecrypt(SymmetricAlgorithm algorithm, byte[] data)
{
    using var encryptor = algorithm.CreateEncryptor();
    using var decryptor = algorithm.CreateDecryptor();
    var encrypted = encryptor.TransformFinalBlock(data, 0, data.Length);
    return decryptor.TransformFinalBlock(encrypted, 0, encrypted.Length);
}
```

`IEnumerable<T>.GetEnumerator()` cũng vậy: `foreach` không cần biết `List<T>` hay `LinkedList<T>` tạo enumerator nào.

Test cho các ví dụ: [`DotNetFactoryMethodTests.cs`](DotNetFactoryMethodTests.cs)
