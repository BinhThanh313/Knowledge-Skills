using System.IO.Compression;
using System.Text;

namespace DesignPatterns.Tests.Decorator;

/// <summary>Decorator có sẵn trong .NET: GZipStream và BufferedStream đều là Stream và đều bọc một Stream.</summary>
public class DotNetDecoratorTests
{
    private static readonly string Text = new('a', 10_000);

    /// <summary>Client chỉ biết Stream, không biết bên trong có bao nhiêu lớp.</summary>
    private static void WriteText(Stream stream)
    {
        using (stream) stream.Write(Encoding.UTF8.GetBytes(Text));
    }

    [Fact]
    public void GZipStream_WrapsStream_CompressesTransparently()
    {
        var plain = new MemoryStream();
        var compressed = new MemoryStream();

        WriteText(plain);
        WriteText(new BufferedStream(new GZipStream(compressed, CompressionMode.Compress)));

        Assert.True(compressed.ToArray().Length < plain.ToArray().Length);
    }

    [Fact]
    public void GZipStream_WrapsCompressedStream_RestoresText()
    {
        var compressed = new MemoryStream();
        WriteText(new GZipStream(compressed, CompressionMode.Compress));

        using var reader = new StreamReader(
            new GZipStream(new MemoryStream(compressed.ToArray()), CompressionMode.Decompress));

        Assert.Equal(Text, reader.ReadToEnd());
    }
}
