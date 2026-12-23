namespace DesignPatterns.Singleton;

/// <summary>Cách 1 (khuyên dùng): Lazy&lt;T&gt; lo việc khởi tạo lười và an toàn đa luồng.</summary>
public sealed class AppConfig
{
    private static readonly Lazy<AppConfig> LazyInstance = new(() => new AppConfig());

    private AppConfig() { }

    public static AppConfig Instance => LazyInstance.Value;

    public DateTimeOffset LoadedAt { get; } = DateTimeOffset.UtcNow;
}

/// <summary>Cách 2: double-checked locking, chỉ nên biết để đọc code cũ.</summary>
public sealed class LockedAppConfig
{
    private static readonly object Lock = new();
    private static volatile LockedAppConfig? _instance;

    private LockedAppConfig() { }

    public static LockedAppConfig Instance
    {
        get
        {
            if (_instance is not null) return _instance;

            lock (Lock)
            {
                return _instance ??= new LockedAppConfig();
            }
        }
    }
}
