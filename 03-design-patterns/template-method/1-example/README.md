# Template Method: ví dụ thực tế

## Vấn đề

Xuất CSV và HTML đều làm: lọc dữ liệu → header → body → footer. Viết riêng gây lặp code (DRY) và khó sửa quy trình chung. Ví dụ đời thực: pha trà và cà phê cùng quy trình đun nước → pha → rót → thêm topping.

![Pha trà, pha cà phê và khung xuất báo cáo](template-method.svg)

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

Code chạy được: [`Reports.cs`](Reports.cs)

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

Test đầy đủ: [`ReportTests.cs`](ReportTests.cs). Chạy riêng phần này (từ thư mục `03-design-patterns`):

```bash
dotnet test --filter "FullyQualifiedName~Tests.TemplateMethod"
```
