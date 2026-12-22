# Template Method

**Nhóm:** Behavioral · **Ý định:** Lớp cha định nghĩa **khung (các bước) của thuật toán**; lớp con **override một số bước** mà không đổi thứ tự tổng thể.

[← Danh sách pattern](README.md)

---

## Output 1: Ví dụ thực tế, code mẫu, unit test

### Vấn đề

Xuất báo cáo ra CSV và PDF. Hai class có quy trình **giống hệt**: lấy dữ liệu → định dạng → ghi file, chỉ khác bước định dạng. Viết riêng thì **lặp code** (vi phạm DRY), sửa quy trình phải sửa ở nhiều nơi.

### Ví dụ đời thực

**Pha đồ uống:** đun nước → pha → rót ra cốc → thêm topping. Pha trà và pha cà phê **cùng quy trình**, chỉ khác bước "pha" và "topping".

### Sơ đồ

```mermaid
classDiagram
    class ReportExporter {
        <<abstract>>
        +Export(data) string
        #FormatBody(rows)* string
        #FormatHeader() string
    }
    class CsvExporter {
        #FormatBody(rows) string
    }
    class HtmlExporter {
        #FormatHeader() string
        #FormatBody(rows) string
    }
    ReportExporter <|-- CsvExporter
    ReportExporter <|-- HtmlExporter
```

- **Template method** (`Export`): không override được, cố định thứ tự.
- **Abstract step**: lớp con **bắt buộc** cài đặt.
- **Hook** (`FormatHeader`): có sẵn mặc định, lớp con **có thể** override.

### Code mẫu

```csharp
public abstract class ReportExporter
{
    // Template method: khung cố định (không virtual)
    public string Export(IEnumerable<Sale> sales)
    {
        var rows = sales.Where(s => s.Amount > 0).ToList();   // bước chung
        return FormatHeader() + FormatBody(rows) + FormatFooter();
    }

    protected abstract string FormatBody(List<Sale> rows);    // bắt buộc override

    protected virtual string FormatHeader() => "";            // hook: tùy chọn
    protected virtual string FormatFooter() => "";
}

public class CsvExporter : ReportExporter
{
    protected override string FormatHeader() => "Product,Amount\n";
    protected override string FormatBody(List<Sale> rows) =>
        string.Join("\n", rows.Select(r => $"{r.Product},{r.Amount}"));
}

public class HtmlExporter : ReportExporter
{
    protected override string FormatHeader() => "<table>";
    protected override string FormatBody(List<Sale> rows) =>
        string.Concat(rows.Select(r => $"<tr><td>{r.Product}</td><td>{r.Amount}</td></tr>"));
    protected override string FormatFooter() => "</table>";
}
```

### Unit test

```csharp
[Fact]
public void Csv_ExportsHeaderAndRows()
{
    var exporter = new CsvExporter();                                   // Arrange
    var sales = new[] { new Sale("Pen", 10), new Sale("Book", 20) };

    var result = exporter.Export(sales);                                // Act

    Assert.Equal("Product,Amount\nPen,10\nBook,20", result);           // Assert
}

[Fact]
public void Export_SkipsNonPositiveAmounts_ForAllFormats()
{
    // Test bước chung một lần qua một lớp con bất kỳ
    var result = new CsvExporter().Export(new[] { new Sale("Free", 0) });
    Assert.Equal("Product,Amount\n", result);
}
```

### Ưu / nhược

| Ưu | Nhược |
|----|-------|
| Gom phần chung về một chỗ (DRY) | Dựa vào **kế thừa** → lớp con gắn chặt với lớp cha |
| Kiểm soát thứ tự các bước | Khó đổi thuật toán **lúc chạy** |
| Lớp con chỉ viết phần khác biệt | Nhiều bước → khó hiểu lớp nào override gì |

**So với Strategy:** Template Method dùng *kế thừa*, đổi một **phần** thuật toán; Strategy dùng *composition*, đổi **toàn bộ** thuật toán lúc chạy. Nguyên tắc "ưu tiên composition hơn kế thừa" → nếu phân vân, chọn Strategy.

**Hollywood Principle:** *"Don't call us, we'll call you."* Lớp cha gọi xuống lớp con, không phải ngược lại.

---

## Output 2: Ví dụ trong .NET

| Nơi dùng | Template method | Bước lớp con điền |
|----------|-----------------|-------------------|
| `BackgroundService` | `StartAsync` / `StopAsync` | `ExecuteAsync` (abstract) |
| `DbContext` (EF Core) | Quá trình khởi tạo model | `OnModelCreating`, `OnConfiguring` (hook) |
| `JsonConverter<T>` | `JsonSerializer` gọi khi gặp kiểu T | `Read`, `Write` |
| `ControllerBase` / filter attributes | Pipeline MVC | `OnActionExecuting`, `OnActionExecuted` |

**`BackgroundService`**

```csharp
public class CleanupWorker : BackgroundService
{
    // .NET lo khởi động, dừng, hủy token; ta chỉ điền phần việc chính
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            Console.WriteLine("Dọn dữ liệu cũ");
            await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
        }
    }
}

builder.Services.AddHostedService<CleanupWorker>();
```

**`DbContext.OnModelCreating` (hook)**

```csharp
public class ShopDbContext : DbContext
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>().HasKey(o => o.Id);
    }
}
```

---

## Output 3: Bài tập nâng cao

**Đề:** Framework **import dữ liệu** từ nhiều nguồn.

**Yêu cầu:**
- [ ] `DataImporter<T>` với template method `Import(string source)` gồm các bước: `Read` → `Parse` → `Validate` → `Save` → `OnCompleted` (hook).
- [ ] `CsvCustomerImporter` và `JsonProductImporter`.
- [ ] `Validate` mặc định loại bỏ bản ghi `null`; lớp con có thể bổ sung quy tắc.
- [ ] Nếu không còn bản ghi hợp lệ → **không gọi** `Save`.
- [ ] `Import` trả về `ImportResult` (số bản ghi đọc / hợp lệ / lỗi).
- [ ] Unit test: thứ tự gọi các bước (dùng lớp con giả ghi lại tên bước), trường hợp rỗng, mỗi importer cụ thể.

**Câu hỏi thêm:** Viết lại bài này bằng Strategy (mỗi bước là một interface). So sánh hai cách.

<details><summary>Gợi ý test thứ tự</summary>

```csharp
class SpyImporter : DataImporter<string>
{
    public List<string> Calls { get; } = new();
    protected override string Read(string s) { Calls.Add("Read"); return s; }
    // ... tương tự các bước khác
}
// Assert.Equal(new[] { "Read", "Parse", "Validate", "Save", "OnCompleted" }, spy.Calls);
```
</details>
