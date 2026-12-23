using DesignPatterns.Singleton;

namespace DesignPatterns.Tests.Singleton;

public class AppConfigTests
{
    private const int TaskCount = 100;

    [Fact]
    public async Task Instance_ManyThreads_IsSameObject()
    {
        var instances = await Task.WhenAll(
            Enumerable.Range(0, TaskCount).Select(_ => Task.Run(() => AppConfig.Instance)));
        Assert.All(instances, instance => Assert.Same(AppConfig.Instance, instance));
    }

    [Fact]
    public async Task Instance_LockedVersionManyThreads_IsSameObject()
    {
        var instances = await Task.WhenAll(
            Enumerable.Range(0, TaskCount).Select(_ => Task.Run(() => LockedAppConfig.Instance)));
        Assert.All(instances, instance => Assert.Same(LockedAppConfig.Instance, instance));
    }

    [Fact]
    public void Constructor_FromOutside_IsNotAccessible() =>
        Assert.Empty(typeof(AppConfig).GetConstructors());
}
