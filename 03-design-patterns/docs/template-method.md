# Template Method

Nhóm: Behavioral. Ý định: lớp cha định nghĩa khung thuật toán, lớp con override một số bước mà không đổi thứ tự tổng thể.

## Vấn đề
Xuất CSV và HTML đều làm: lọc dữ liệu → header → body → footer. Viết riêng gây lặp code (DRY) và khó sửa quy trình chung. Ví dụ đời thực: pha trà và cà phê cùng quy trình đun nước → pha → rót → thêm topping.

![Pha trà, pha cà phê và khung xuất báo cáo](images/template-method.svg)

| Vai trò | Đời thực | Trong code |
| --- | --- | --- |
| Abstract Class | Quy trình pha đồ uống | `ReportExporter` |
| Template Method | Thứ tự các bước | `Export` |
| Concrete Class | Trà, cà phê | `CsvExporter`, `HtmlExporter` |

## Sơ đồ

```mermaid
classDiagram
    class ReportExporter {
        <<abstract>>
        +Export(data) string
        #FormatBody(rows)* string
        #FormatHeader() string
    }
    ReportExporter <|-- CsvExporter
    ReportExporter <|-- HtmlExporter
```

Template method (`Export`) không `virtual`; bước abstract bắt buộc override; hook (`FormatHeader`) có mặc định, tùy chọn override.

## Code

```csharp
public abstract class ReportExporter
{
    /// <summary>Template method: không virtual nên lớp con không đổi được thứ tự các bước.</summary>
    public string Export(IEnumerable<Sale> sales)
    {
        var rows = sales.Where(sale => sale.Amount > 0).ToList();
        return FormatHeader() + FormatBody(rows) + FormatFooter();
    }

    protected abstract string FormatBody(IReadOnlyList<Sale> rows);

    protected virtual string FormatHeader() => "";

    protected virtual string FormatFooter() => "";

    // Cố định culture: máy tiếng Việt viết 10,5 sẽ làm hỏng cột CSV.
    protected static string FormatAmount(decimal amount) => amount.ToString(CultureInfo.InvariantCulture);
}

public sealed class CsvExporter : ReportExporter
{
    protected override string FormatHeader() => "Product,Amount\n";

    protected override string FormatBody(IReadOnlyList<Sale> rows) =>
        string.Join("\n", rows.Select(row => $"{Quote(row.Product)},{FormatAmount(row.Amount)}"));

    private static string Quote(string value) => $"\"{value.Replace("\"", "\"\"")}\"";
}
```

Code chạy được: [`TemplateMethod/Reports.cs`](../src/DesignPatterns/TemplateMethod/Reports.cs)

## Unit test

Test khung bằng một lớp con tối giản, rồi test riêng phần định dạng của từng lớp con.

```csharp
private sealed class MinimalExporter : ReportExporter
{
    protected override string FormatHeader() => "[";
    protected override string FormatBody(IReadOnlyList<Sale> rows) => string.Join(",", rows.Select(row => row.Product));
    protected override string FormatFooter() => "]";
}

[Fact]
public void Export_AnyExporter_FiltersThenWritesHeaderBodyFooter() =>
    Assert.Equal("[Pen]", new MinimalExporter().Export(Sales));

[Fact]
public void Export_Csv_WritesHeaderAndRows() =>
    Assert.Equal("Product,Amount\n\"Pen\",10.5", new CsvExporter().Export(Sales));
```

Test đầy đủ: [`TemplateMethod/ReportTests.cs`](../src/DesignPatterns.Tests/TemplateMethod/ReportTests.cs). Chạy riêng phần này (từ thư mục `03-design-patterns`):

```bash
dotnet test src/DesignPatterns.sln --filter "FullyQualifiedName~Tests.TemplateMethod"
```

## Ưu / nhược

| Ưu | Nhược |
| --- | --- |
| Gom phần chung (DRY), kiểm soát thứ tự bước | Gắn chặt với lớp cha (kế thừa), khó đổi lúc chạy |
| Lớp con chỉ viết phần khác biệt | Nhiều bước khiến khó theo dõi override |

Không dùng khi: cần đổi toàn bộ thuật toán lúc chạy (dùng Strategy — composition). Hollywood Principle: "Don't call us, we'll call you" (lớp cha gọi lớp con).

## Trong .NET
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

Code: [`TemplateMethod/DotNetHooks.cs`](../src/DesignPatterns/TemplateMethod/DotNetHooks.cs)

Test cho các ví dụ: [`TemplateMethod/DotNetTemplateMethodTests.cs`](../src/DesignPatterns.Tests/TemplateMethod/DotNetTemplateMethodTests.cs)

## Bài tập nâng cao
Xây `DataImporter<T>` với template method `Import(string source)`: `Read` → `Parse` → `Validate` → `Save` → `OnCompleted` (hook).
- Viết `CsvCustomerImporter`, `JsonProductImporter`; `Validate` mặc định bỏ bản ghi `null`.
- Không còn bản ghi hợp lệ thì không gọi `Save`; trả `ImportResult` (đọc / hợp lệ / lỗi).
- Viết unit test kiểm tra thứ tự gọi các bước (dùng spy), trường hợp rỗng và từng importer.

<details>
<summary>Lời giải</summary>

- Code: [`TemplateMethod/Importers.cs`](../src/DesignPatterns/TemplateMethod/Importers.cs)
- Test: [`TemplateMethod/ImporterTests.cs`](../src/DesignPatterns.Tests/TemplateMethod/ImporterTests.cs)

```csharp
public ImportResult Import(string source)
{
    var rawRecords = Read(source);
    var records = rawRecords.Select(Parse).ToList();
    var validRecords = KeepValid(records);

    if (validRecords.Count > 0) Save(validRecords);

    var result = new ImportResult(rawRecords.Count, validRecords.Count, rawRecords.Count - validRecords.Count);
    OnCompleted(result);
    return result;
}
```

Điểm cần chú ý:
- `Import` không `virtual`, nên lớp con không thể bỏ bước `Validate` hay đổi thứ tự.
- Importer nhận hàm đọc file (`Func<string, string>`) và `IRecordStore<T>` qua constructor, nhờ vậy test không cần file hay database.
- Một bản ghi hỏng được tính vào `Failed`, không làm dừng cả lần import.
- Override `Validate` gọi lại `base.Validate` để giữ quy tắc bỏ `null` của lớp cha (LSP).

</details>
