using System.Text;

namespace DesignPatterns.Adapter;

/// <summary>
/// Adapter tự viết cho một kiểu của .NET: code chỉ biết ghi ra <see cref="TextWriter"/>
/// (ví dụ Console.SetOut) nay ghi được vào một hàm nhận từng dòng (logger, ITestOutputHelper...).
/// Dòng cuối chưa có '\n' được đẩy ra khi Flush hoặc Dispose.
/// </summary>
public sealed class DelegateTextWriter(Action<string> writeLine) : TextWriter
{
    private readonly StringBuilder _line = new();

    public override Encoding Encoding => Encoding.UTF8;

    // Mọi overload Write/WriteLine của TextWriter cuối cùng đều gọi về Write(char).
    public override void Write(char value)
    {
        if (value == '\n') Emit();
        else if (value != '\r') _line.Append(value);
    }

    public override void Flush()
    {
        if (_line.Length > 0) Emit();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) Flush();
        base.Dispose(disposing);
    }

    private void Emit()
    {
        writeLine(_line.ToString());
        _line.Clear();
    }
}
