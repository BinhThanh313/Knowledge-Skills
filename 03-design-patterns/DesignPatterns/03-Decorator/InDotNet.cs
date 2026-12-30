namespace DesignPatterns.Decorator;

public static class InDotNet
{
    public static string Run()
    {
        using var storage = new MemoryStream();
        using Stream buffered = new BufferedStream(storage);
        buffered.WriteByte(65);
        long bytesBefore = storage.Length;
        buffered.Flush();
        return $"Số byte trong luồng gốc trước và sau Flush() • {bytesBefore} → {storage.Length}";
    }
}
