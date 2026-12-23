using DesignPatterns.Singleton;
using Microsoft.Extensions.DependencyInjection;

namespace DesignPatterns.Tests.Singleton;

// Mọi test đụng tới GlobalRequestCounter phải nằm chung class này: xUnit chạy các class song song,
// để ở hai class thì chúng làm sai số đếm của nhau. Đây chính là nhược điểm của cách A.
public class GlobalRequestCounterTests
{
    private const int TaskCount = 1_000;

    [Fact]
    public async Task Increment_ManyTasks_CountsEveryCall()
    {
        // Không thể đòi Count == 1000 vì không reset được: test khác có thể đã tăng trước đó.
        var before = GlobalRequestCounter.Instance.Count;

        await Task.WhenAll(Enumerable.Range(0, TaskCount).Select(_ => Task.Run(GlobalRequestCounter.Instance.Increment)));

        Assert.Equal(before + TaskCount, GlobalRequestCounter.Instance.Count);
    }

    [Fact]
    public void CreateReport_GlobalService_IncrementsSharedCounter()
    {
        var before = GlobalRequestCounter.Instance.Count;
        new GlobalReportService().CreateReport("Doanh thu");
        Assert.Equal(before + 1, GlobalRequestCounter.Instance.Count);
    }
}

public class RequestCounterTests
{
    private const int TaskCount = 1_000;

    private sealed class FakeCounter : IRequestCounter
    {
        public long Count { get; private set; }
        public void Increment() => Count++;
    }

    [Fact]
    public async Task Increment_ManyTasks_CountsEveryCall()
    {
        var counter = new RequestCounter();
        await Task.WhenAll(Enumerable.Range(0, TaskCount).Select(_ => Task.Run(counter.Increment)));
        Assert.Equal(TaskCount, counter.Count);
    }

    [Fact]
    public void CreateReport_FakeCounter_IncrementsOnce()
    {
        var counter = new FakeCounter();
        Assert.Equal("Báo cáo: Doanh thu", new ReportService(counter).CreateReport("Doanh thu"));
        Assert.Equal(1, counter.Count);
    }

    [Fact]
    public void AddSingleton_TwoReportServices_ShareOneCounter()
    {
        using var provider = new ServiceCollection()
            .AddSingleton<IRequestCounter, RequestCounter>()
            .AddTransient<ReportService>()
            .BuildServiceProvider();

        provider.GetRequiredService<ReportService>().CreateReport("A");
        provider.GetRequiredService<ReportService>().CreateReport("B");

        Assert.Equal(2, provider.GetRequiredService<IRequestCounter>().Count);
    }
}
