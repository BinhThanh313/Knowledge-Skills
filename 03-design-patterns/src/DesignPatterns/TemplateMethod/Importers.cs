using System.Diagnostics.CodeAnalysis;
using System.Text.Json;

namespace DesignPatterns.TemplateMethod;

public sealed record ImportResult(int Read, int Valid, int Failed);

public interface IRecordStore<in T>
{
    void SaveAll(IReadOnlyList<T> records);
}

public abstract class DataImporter<T> where T : class
{
    /// <summary>Template method: Read → Parse → Validate → Save → OnCompleted.</summary>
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

    protected abstract IReadOnlyList<string> Read(string source);

    /// <summary>Trả null khi bản ghi không đọc được; <see cref="Validate"/> sẽ loại nó.</summary>
    protected abstract T? Parse(string rawRecord);

    protected virtual bool Validate([NotNullWhen(true)] T? record) => record is not null;

    protected abstract void Save(IReadOnlyList<T> records);

    /// <summary>Hook: mặc định không làm gì.</summary>
    protected virtual void OnCompleted(ImportResult result) { }

    private List<T> KeepValid(IEnumerable<T?> records)
    {
        var valid = new List<T>();
        foreach (var record in records)
        {
            if (Validate(record)) valid.Add(record);
        }
        return valid;
    }
}

public sealed record Customer(string Name, string Email);

/// <summary>Đọc CSV đơn giản "name,email" có dòng tiêu đề, không hỗ trợ dấu phẩy trong ngoặc kép.</summary>
/// <param name="readText">Đọc nội dung từ source, thường là File.ReadAllText.</param>
public sealed class CsvCustomerImporter(Func<string, string> readText, IRecordStore<Customer> store)
    : DataImporter<Customer>
{
    private const int HeaderLines = 1;

    protected override IReadOnlyList<string> Read(string source) =>
        readText(source)
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Skip(HeaderLines)
            .ToList();

    protected override Customer? Parse(string rawRecord) =>
        rawRecord.Split(',', StringSplitOptions.TrimEntries) is [var name, var email] ? new Customer(name, email) : null;

    protected override bool Validate([NotNullWhen(true)] Customer? record) =>
        base.Validate(record) && record.Name.Length > 0 && record.Email.Contains('@');

    protected override void Save(IReadOnlyList<Customer> records) => store.SaveAll(records);
}

public sealed record Product(string? Name, decimal Price);

/// <summary>Đọc một mảng JSON các sản phẩm.</summary>
/// <param name="readText">Đọc nội dung từ source, thường là File.ReadAllText.</param>
public sealed class JsonProductImporter(Func<string, string> readText, IRecordStore<Product> store)
    : DataImporter<Product>
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    protected override IReadOnlyList<string> Read(string source)
    {
        using var document = JsonDocument.Parse(readText(source));
        return document.RootElement.EnumerateArray().Select(element => element.GetRawText()).ToList();
    }

    protected override Product? Parse(string rawRecord)
    {
        try
        {
            return JsonSerializer.Deserialize<Product>(rawRecord, Options);
        }
        catch (JsonException)
        {
            return null; // Một bản ghi sai kiểu được tính là lỗi, không làm hỏng cả lần import.
        }
    }

    protected override bool Validate([NotNullWhen(true)] Product? record) =>
        base.Validate(record) && !string.IsNullOrWhiteSpace(record.Name) && record.Price > 0;

    protected override void Save(IReadOnlyList<Product> records) => store.SaveAll(records);
}
