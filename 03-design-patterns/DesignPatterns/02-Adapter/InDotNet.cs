using System.Text;

namespace DesignPatterns.Adapter;

public static class InDotNet
{
    public static string Run()
    {
        byte[] bytes = Encoding.UTF8.GetBytes("Chào bạn");
        using var stream = new MemoryStream(bytes);
        using TextReader reader = new StreamReader(stream, Encoding.UTF8);
        return reader.ReadToEnd();
    }
}
