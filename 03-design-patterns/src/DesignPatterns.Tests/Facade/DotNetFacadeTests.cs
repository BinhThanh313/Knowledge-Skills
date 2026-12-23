using System.Buffers;
using System.Text;
using System.Text.Json;

namespace DesignPatterns.Tests.Facade;

/// <summary>Facade có sẵn trong .NET: so một lời gọi với các bước nó che đi.</summary>
public class DotNetFacadeTests
{
    [Fact]
    public void ReadAllText_OneCall_EqualsManualStreams()
    {
        var path = Path.GetTempFileName();
        try
        {
            File.WriteAllText(path, "Xin chào");
            Assert.Equal(ReadManually(path), File.ReadAllText(path));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Serialize_OneCall_EqualsManualWriter() =>
        Assert.Equal(WriteJsonManually("An", 20), JsonSerializer.Serialize(new { Name = "An", Age = 20 }));

    private static string ReadManually(string path)
    {
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        using var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        return reader.ReadToEnd();
    }

    private static string WriteJsonManually(string name, int age)
    {
        var buffer = new ArrayBufferWriter<byte>();
        using (var writer = new Utf8JsonWriter(buffer))
        {
            writer.WriteStartObject();
            writer.WriteString("Name", name);
            writer.WriteNumber("Age", age);
            writer.WriteEndObject();
        }
        return Encoding.UTF8.GetString(buffer.WrittenSpan);
    }
}
