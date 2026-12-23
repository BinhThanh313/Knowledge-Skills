# Adapter trong .NET

| Adapter | Adaptee (đang có) | Target (client cần) |
| --- | --- | --- |
| `StreamReader` | `Stream` (byte) | `TextReader` (chuỗi) |
| `Comparer<T>.Create` | Lambda `Comparison<T>` | `IComparer<T>` |
| Logging provider (Serilog, NLog) | API riêng của thư viện | `ILogger` |
| `DbDataAdapter` (ADO.NET) | Lệnh SQL và kết quả từ database | `DataSet` / `DataTable` |

Ví dụ 1, `StreamReader`: `CountLines` chỉ biết `TextReader`, nhưng đọc được file, mạng hay bộ nhớ vì mọi `Stream` đều bọc được.

```csharp
int CountLines(TextReader reader) { /* gọi reader.ReadLine() đến khi null */ }

using var bytes = new MemoryStream(Encoding.UTF8.GetBytes("Hà Nội\nĐà Nẵng"));
using var reader = new StreamReader(bytes, Encoding.UTF8);
CountLines(reader); // 2
```

Ví dụ 2, `Comparer<T>.Create`: `SortedSet` đòi `IComparer<string>`, ta chỉ có lambda.

```csharp
var set = new SortedSet<string>(Comparer<string>.Create((a, b) => a.Length.CompareTo(b.Length)));
```

Ví dụ 3, tự viết adapter cho kiểu của .NET: [`DelegateTextWriter`](DelegateTextWriter.cs) kế thừa `TextWriter` và đẩy từng dòng vào một `Action<string>`. Nhờ đó đưa được output của `Console` vào kết quả test xUnit mà không sửa code đang gọi `Console.WriteLine`:

```csharp
Console.SetOut(new DelegateTextWriter(testOutputHelper.WriteLine));
```

Test cho cả ba ví dụ: [`DotNetAdapterTests.cs`](DotNetAdapterTests.cs)
