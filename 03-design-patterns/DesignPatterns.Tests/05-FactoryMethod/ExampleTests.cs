using DesignPatterns.FactoryMethod;

namespace DesignPatterns.Tests.FactoryMethod;

public class ExampleTests
{
    [Fact]
    public void Email_KeepsSchoolName()
    {
        var announcer = new EmailAnnouncer();

        Assert.Equal("Email | [Trường A] Lịch học", announcer.Announce("Lịch học"));
    }

    [Fact]
    public void Sms_KeepsSchoolName()
    {
        var announcer = new SmsAnnouncer();

        Assert.Equal("SMS | [Trường A] Lịch học", announcer.Announce("Lịch học"));
    }
}
