using System.Collections.ObjectModel;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace DesignPatterns.TemplateMethod;

/// <summary>Collection&lt;T&gt; giữ khung Add/Insert, ta chỉ override bước InsertItem.</summary>
public sealed class NonBlankStrings : Collection<string>
{
    protected override void InsertItem(int index, string item)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(item);
        base.InsertItem(index, item);
    }
}

/// <summary>JsonSerializer giữ khung duyệt JSON, ta chỉ viết bước đọc và ghi ngày dạng dd/MM/yyyy.</summary>
public sealed class VietnameseDateConverter : JsonConverter<DateOnly>
{
    private const string Format = "dd/MM/yyyy";

    public override DateOnly Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        DateOnly.TryParseExact(reader.GetString(), Format, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
            ? date
            : throw new JsonException($"Ngày phải có dạng {Format}.");

    public override void Write(Utf8JsonWriter writer, DateOnly value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value.ToString(Format, CultureInfo.InvariantCulture));
}
