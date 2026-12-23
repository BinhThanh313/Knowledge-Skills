using System.Globalization;
using System.Net;

namespace DesignPatterns.TemplateMethod;

public sealed record Sale(string Product, decimal Amount);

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

public sealed class HtmlExporter : ReportExporter
{
    protected override string FormatHeader() => "<table>";

    protected override string FormatBody(IReadOnlyList<Sale> rows) => string.Concat(rows.Select(FormatRow));

    protected override string FormatFooter() => "</table>";

    private static string FormatRow(Sale row) =>
        $"<tr><td>{WebUtility.HtmlEncode(row.Product)}</td><td>{FormatAmount(row.Amount)}</td></tr>";
}
