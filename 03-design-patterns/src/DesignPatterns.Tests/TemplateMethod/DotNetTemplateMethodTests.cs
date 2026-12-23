using System.Text.Json;
using DesignPatterns.TemplateMethod;

namespace DesignPatterns.Tests.TemplateMethod;

/// <summary>.NET giữ khung, ta chỉ override một bước.</summary>
public class DotNetTemplateMethodTests
{
    private static readonly JsonSerializerOptions Options = new() { Converters = { new VietnameseDateConverter() } };

    [Fact]
    public void Add_BlankItem_IsRejectedByOverriddenStep()
    {
        // Add không được override, nhưng nó gọi InsertItem của lớp con.
        var names = new NonBlankStrings { "An" };
        Assert.Throws<ArgumentException>(() => names.Add(" "));
        Assert.Equal(["An"], names);
    }

    [Fact]
    public void Serialize_CustomConverter_RoundTripsVietnameseDate()
    {
        var json = JsonSerializer.Serialize(new DateOnly(2025, 9, 2), Options);
        Assert.Equal("02/09/2025", JsonDocument.Parse(json).RootElement.GetString());
        Assert.Equal(new DateOnly(2025, 9, 2), JsonSerializer.Deserialize<DateOnly>(json, Options));
    }

    [Fact]
    public void Deserialize_WrongFormat_Throws() =>
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<DateOnly>("\"2025-09-02\"", Options));
}
