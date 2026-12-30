using DesignPatterns.FactoryMethod;

namespace DesignPatterns.Tests.FactoryMethod;

public class ExerciseTests
{
    [Fact]
    public void Push_KeepsShortMessage()
    {
        var notice = new PushNotice();

        Assert.Equal("Push | [Trường A] Lịch học", notice.Send("Lịch học"));
    }

    [Fact]
    public void Push_LimitsTextTo30CharsWithSchoolName()
    {
        var notice = new PushNotice();

        string result = notice.Send("123456789012345678901234567890");

        Assert.Equal("Push | [Trường A] 123456789012345678…", result);
    }
}
