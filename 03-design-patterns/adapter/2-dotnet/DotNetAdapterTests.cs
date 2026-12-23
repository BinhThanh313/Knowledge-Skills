using System.Text;
using DesignPatterns.Adapter;

namespace DesignPatterns.Tests.Adapter;

/// <summary>Các adapter có sẵn trong .NET và một adapter tự viết cho kiểu của .NET.</summary>
public class DotNetAdapterTests
{
    /// <summary>Client chỉ biết TextReader, không biết byte hay encoding.</summary>
    private static int CountLines(TextReader reader)
    {
        var count = 0;
        while (reader.ReadLine() is not null) count++;
        return count;
    }

    [Fact]
    public void StreamReader_ByteStream_ReadsAsTextReader()
    {
        using var bytes = new MemoryStream(Encoding.UTF8.GetBytes("Hà Nội\nĐà Nẵng"));
        using var reader = new StreamReader(bytes, Encoding.UTF8);
        Assert.Equal(2, CountLines(reader));
    }

    [Fact]
    public void ComparerCreate_Lambda_SortsAsIComparer()
    {
        // SortedSet cần IComparer<string>, ta chỉ có một lambda.
        IComparer<string> byLength = Comparer<string>.Create((a, b) => a.Length.CompareTo(b.Length));
        var set = new SortedSet<string>(byLength) { "ccc", "a", "bb" };
        Assert.Equal(["a", "bb", "ccc"], set);
    }

    [Fact]
    public void DelegateTextWriter_WriteText_CallsBackPerLine()
    {
        var lines = new List<string>();
        using (TextWriter writer = new DelegateTextWriter(lines.Add))
        {
            writer.WriteLine("Xin chào");
            writer.Write("a");
            writer.Write(1);
        }
        Assert.Equal(["Xin chào", "a1"], lines);
    }
}
