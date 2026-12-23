namespace DesignPatterns.Singleton;

// ----- Cách A: Singleton tự viết -----

public sealed class GlobalRequestCounter
{
    private static readonly Lazy<GlobalRequestCounter> LazyInstance = new(() => new GlobalRequestCounter());
    private long _count;

    private GlobalRequestCounter() { }

    public static GlobalRequestCounter Instance => LazyInstance.Value;

    public long Count => Interlocked.Read(ref _count);

    public void Increment() => Interlocked.Increment(ref _count);
}

/// <summary>Nhìn constructor không biết class này dùng bộ đếm, và test không thay được bộ đếm.</summary>
public sealed class GlobalReportService
{
    public string CreateReport(string title)
    {
        GlobalRequestCounter.Instance.Increment();
        return $"Báo cáo: {title}";
    }
}

// ----- Cách B: class thường, DI container giữ một instance (AddSingleton) -----

public interface IRequestCounter
{
    long Count { get; }
    void Increment();
}

public sealed class RequestCounter : IRequestCounter
{
    private long _count;

    public long Count => Interlocked.Read(ref _count);

    public void Increment() => Interlocked.Increment(ref _count);
}

public sealed class ReportService(IRequestCounter counter)
{
    public string CreateReport(string title)
    {
        counter.Increment();
        return $"Báo cáo: {title}";
    }
}
