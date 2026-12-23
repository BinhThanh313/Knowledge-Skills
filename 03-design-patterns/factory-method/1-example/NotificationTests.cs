using DesignPatterns.FactoryMethod;

namespace DesignPatterns.Tests.FactoryMethod;

public class NotificationServiceTests
{
    private readonly StringWriter _output = new();

    private sealed class SpySender : INotificationSender
    {
        public List<string> Sent { get; } = [];
        public void Send(string message) => Sent.Add(message);
    }

    /// <summary>Override factory method để đưa sender giả vào.</summary>
    private sealed class TestNotificationService(INotificationSender sender) : NotificationService
    {
        protected override INotificationSender CreateSender() => sender;
    }

    [Fact]
    public void Notify_AnySender_SendsMessageThroughCreatedSender()
    {
        var spy = new SpySender();
        new TestNotificationService(spy).Notify("Xin chào");
        Assert.Equal(["Xin chào"], spy.Sent);
    }

    [Fact]
    public void Notify_EmailService_UsesEmailSender()
    {
        new EmailNotificationService(_output).Notify("Hi");
        Assert.Equal("Email: Hi", _output.ToString());
    }

    [Fact]
    public void Notify_SmsService_UsesSmsSender()
    {
        new SmsNotificationService(_output).Notify("Hi");
        Assert.Equal("SMS: Hi", _output.ToString());
    }
}

public class SenderFactoryTests
{
    [Theory]
    [InlineData("email", typeof(EmailSender))]
    [InlineData("sms", typeof(SmsSender))]
    public void Create_KnownChannel_ReturnsMatchingSender(string channel, Type expected) =>
        Assert.IsType(expected, SenderFactory.Create(channel, TextWriter.Null));

    [Fact]
    public void Create_UnknownChannel_Throws() =>
        Assert.Throws<ArgumentException>(() => SenderFactory.Create("fax", TextWriter.Null));
}
