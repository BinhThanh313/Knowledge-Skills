using System.Buffers;
using Microsoft.Extensions.DependencyInjection;

namespace DesignPatterns.Tests.Singleton;

/// <summary>Singleton có sẵn trong .NET và ba lifetime của DI container.</summary>
public class DotNetSingletonTests
{
    private sealed class Service;

    private sealed class Holder(Service service)
    {
        public Service Service => service;
    }

    [Fact]
    public void SharedInstances_AccessedTwice_AreSameObject()
    {
        Assert.Same(ArrayPool<byte>.Shared, ArrayPool<byte>.Shared);
        Assert.Same(StringComparer.Ordinal, StringComparer.Ordinal);
    }

    [Theory]
    [InlineData(ServiceLifetime.Singleton, true, true)]
    [InlineData(ServiceLifetime.Scoped, true, false)]
    [InlineData(ServiceLifetime.Transient, false, false)]
    public void GetRequiredService_ByLifetime_SharesInstance(
        ServiceLifetime lifetime, bool sameInScope, bool sameAcrossScopes)
    {
        using var provider = new ServiceCollection()
            .Add<Service>(lifetime)
            .BuildServiceProvider();
        using var scope = provider.CreateScope();
        using var otherScope = provider.CreateScope();

        var service = scope.ServiceProvider.GetRequiredService<Service>();

        Assert.Equal(sameInScope, ReferenceEquals(service, scope.ServiceProvider.GetRequiredService<Service>()));
        Assert.Equal(sameAcrossScopes, ReferenceEquals(service, otherScope.ServiceProvider.GetRequiredService<Service>()));
    }

    [Fact]
    public void BuildServiceProvider_SingletonHoldsScoped_IsRejectedByValidation()
    {
        var services = new ServiceCollection().AddScoped<Service>().AddSingleton<Holder>();
        var options = new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true };

        // Captive dependency: ValidateScopes phát hiện ngay khi build container.
        Assert.Throws<AggregateException>(() => services.BuildServiceProvider(options));
    }
}

internal static class ServiceCollectionTestExtensions
{
    public static IServiceCollection Add<T>(this IServiceCollection services, ServiceLifetime lifetime)
    {
        services.Add(new ServiceDescriptor(typeof(T), typeof(T), lifetime));
        return services;
    }
}
