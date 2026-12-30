using DesignPatterns.FactoryMethod;

namespace DesignPatterns.Tests.FactoryMethod;

public class ExampleTests
{
    [Fact]
    public void Email_KeepsSchoolName()
    {
        var notice = new EmailNotice();

        Assert.Equal("Email | [Trường A] Lịch học", notice.Send("Lịch học"));
    }

    [Fact]
    public void Sms_KeepsSchoolName()
    {
        var notice = new SmsNotice();

        Assert.Equal("SMS | [Trường A] Lịch học", notice.Send("Lịch học"));
    }
}
