using System.Globalization;
using DesignPatterns.TemplateMethod;

namespace DesignPatterns.Tests.TemplateMethod;

public class ReportExporterTests
{
    private static readonly Sale[] Sales = [new("Pen", 10.5m), new("Free", 0)];

    /// <summary>Lớp con tối giản: test khung Export mà không dính tới CSV hay HTML.</summary>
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

    [Fact]
    public void Export_Html_WritesTable() =>
        Assert.Equal("<table><tr><td>Pen</td><td>10.5</td></tr></table>", new HtmlExporter().Export(Sales));

    [Fact]
    public void Export_SpecialCharacters_AreEscaped()
    {
        Sale[] sales = [new("a,\"b\"<c>", 1)];
        Assert.EndsWith("\"a,\"\"b\"\"<c>\",1", new CsvExporter().Export(sales));
        Assert.Contains("a,&quot;b&quot;&lt;c&gt;", new HtmlExporter().Export(sales));
    }

    [Fact]
    public void Export_VietnameseCulture_KeepsDecimalPoint()
    {
        var original = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo("vi-VN");
        try
        {
            Assert.EndsWith(",10.5", new CsvExporter().Export(Sales));
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }
}
