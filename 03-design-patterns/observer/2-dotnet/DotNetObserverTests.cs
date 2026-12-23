using System.Collections.ObjectModel;

namespace DesignPatterns.Tests.Observer;

/// <summary>Observer có sẵn trong .NET.</summary>
public class DotNetObserverTests
{
    [Fact]
    public void CollectionChanged_ItemAdded_NotifiesHandlerUntilUnsubscribed()
    {
        var cart = new ObservableCollection<string>();
        var notifications = 0;
        void OnChanged(object? sender, EventArgs e) => notifications++;

        cart.CollectionChanged += OnChanged;    // Subscribe
        cart.Add("Bút");
        cart.CollectionChanged -= OnChanged;    // Unsubscribe
        cart.Add("Vở");

        Assert.Equal(1, notifications);
    }

    [Fact]
    public void Register_DisposedRegistration_IsNotNotifiedOnCancel()
    {
        using var source = new CancellationTokenSource();
        var notified = new List<string>();
        source.Token.Register(() => notified.Add("còn đăng ký"));
        var registration = source.Token.Register(() => notified.Add("đã hủy"));

        registration.Dispose();
        source.Cancel();

        Assert.Equal(["còn đăng ký"], notified);
    }
}
