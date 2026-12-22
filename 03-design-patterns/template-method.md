# Template Method

Nhóm: Behavioral. Ý định: lớp cha định nghĩa khung thuật toán, lớp con override một số bước mà không đổi thứ tự tổng thể.

## Vấn đề
Xuất CSV và HTML đều làm: lọc dữ liệu → header → body → footer. Viết riêng gây lặp code (DRY) và khó sửa quy trình chung. Ví dụ đời thực: pha trà và cà phê cùng quy trình đun nước → pha → rót → thêm topping.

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
public abstract class ReportExporter {
    public string Export(IEnumerable<Sale> sales) {
        var rows = sales.Where(s => s.Amount > 0).ToList();
        return FormatHeader() + FormatBody(rows) + FormatFooter();
    }
    protected abstract string FormatBody(List<Sale> rows);
    protected virtual string FormatHeader() => "";
    protected virtual string FormatFooter() => "";
}
public class CsvExporter : ReportExporter {
    protected override string FormatHeader() => "Product,Amount\n";
    protected override string FormatBody(List<Sale> rows) => string.Join("\n", rows.Select(r => $"{r.Product},{r.Amount}"));
}
public class HtmlExporter : ReportExporter {
    protected override string FormatHeader() => "<table>";
    protected override string FormatBody(List<Sale> rows) => string.Concat(rows.Select(r => $"<tr><td>{r.Product}</td><td>{r.Amount}</td></tr>"));
    protected override string FormatFooter() => "</table>";
}
```

## Unit test

```csharp
[Fact]
public void Csv_ExportsHeaderAndRows() {
    var result = new CsvExporter().Export([new Sale("Pen", 10), new Sale("Free", 0)]);
    Assert.Equal("Product,Amount\nPen,10", result);
}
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

## Bài tập
Xây `DataImporter<T>` với template method `Import(string source)`: `Read` → `Parse` → `Validate` → `Save` → `OnCompleted` (hook).
- Viết `CsvCustomerImporter`, `JsonProductImporter`; `Validate` mặc định bỏ bản ghi `null`.
- Không còn bản ghi hợp lệ thì không gọi `Save`; trả `ImportResult` (đọc / hợp lệ / lỗi).
- Viết unit test kiểm tra thứ tự gọi các bước (dùng spy), trường hợp rỗng và từng importer.
