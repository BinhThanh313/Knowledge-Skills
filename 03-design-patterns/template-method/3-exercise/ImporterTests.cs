using System.Diagnostics.CodeAnalysis;
using DesignPatterns.TemplateMethod;

namespace DesignPatterns.Tests.TemplateMethod;

public class DataImporterTests
{
    /// <summary>Spy: ghi lại thứ tự các bước. Bản ghi "x" được coi là không đọc được.</summary>
    private sealed class SpyImporter : DataImporter<string>
    {
        public List<string> Steps { get; } = [];

        protected override IReadOnlyList<string> Read(string source)
        {
            Steps.Add("Read");
            return source.Split(',', StringSplitOptions.RemoveEmptyEntries);
        }

        protected override string? Parse(string rawRecord)
        {
            Steps.Add("Parse");
            return rawRecord == "x" ? null : rawRecord;
        }

        protected override bool Validate([NotNullWhen(true)] string? record)
        {
            Steps.Add("Validate");
            return base.Validate(record);
        }

        protected override void Save(IReadOnlyList<string> records) => Steps.Add($"Save {string.Join(",", records)}");

        protected override void OnCompleted(ImportResult result) => Steps.Add("OnCompleted");
    }

    [Fact]
    public void Import_ValidRecord_RunsStepsInOrder()
    {
        var importer = new SpyImporter();
        importer.Import("a");
        Assert.Equal(["Read", "Parse", "Validate", "Save a", "OnCompleted"], importer.Steps);
    }

    [Fact]
    public void Import_MixedRecords_SavesOnlyValidAndCountsAll()
    {
        var importer = new SpyImporter();
        var result = importer.Import("a,x,b");
        Assert.Equal(new ImportResult(Read: 3, Valid: 2, Failed: 1), result);
        Assert.Contains("Save a,b", importer.Steps);
    }

    [Theory]
    [InlineData("", 0)]     // nguồn rỗng
    [InlineData("x", 1)]    // không còn bản ghi hợp lệ
    public void Import_NoValidRecords_DoesNotSave(string source, int read)
    {
        var importer = new SpyImporter();
        Assert.Equal(new ImportResult(read, Valid: 0, Failed: read), importer.Import(source));
        Assert.DoesNotContain(importer.Steps, step => step.StartsWith("Save"));
        Assert.Equal("OnCompleted", importer.Steps[^1]);
    }
}

public class ConcreteImporterTests
{
    private sealed class FakeStore<T> : IRecordStore<T>
    {
        public List<T> Saved { get; } = [];
        public void SaveAll(IReadOnlyList<T> records) => Saved.AddRange(records);
    }

    [Fact]
    public void Import_Csv_SavesValidCustomers()
    {
        const string csv = "name,email\r\nAn, an@example.com\r\nBình,sai-email\r\nthiếu cột\r\n";
        var store = new FakeStore<Customer>();

        var result = new CsvCustomerImporter(_ => csv, store).Import("customers.csv");

        Assert.Equal(new ImportResult(Read: 3, Valid: 1, Failed: 2), result);
        Assert.Equal([new Customer("An", "an@example.com")], store.Saved);
    }

    [Fact]
    public void Import_Json_SavesValidProducts()
    {
        const string json = """
            [
              { "name": "Bút", "price": 5000 },
              { "name": "Vở", "price": 0 },
              { "price": 1000 },
              { "name": "Thước", "price": "rẻ" },
              null
            ]
            """;
        var store = new FakeStore<Product>();

        var result = new JsonProductImporter(_ => json, store).Import("products.json");

        Assert.Equal(new ImportResult(Read: 5, Valid: 1, Failed: 4), result);
        Assert.Equal([new Product("Bút", 5_000)], store.Saved);
    }

    [Fact]
    public void Import_AnySource_PassesSourceToReader()
    {
        string? requested = null;
        string ReadText(string source)
        {
            requested = source;
            return "[]";
        }

        new JsonProductImporter(ReadText, new FakeStore<Product>()).Import("products.json");

        Assert.Equal("products.json", requested);
    }
}
