using DesignPatterns.FactoryMethod;

namespace DesignPatterns.Tests.FactoryMethod;

public class ExerciseTests
{
    [Fact]
    public void Push_KeepsShortMessage()
    {
        var announcer = new PushAnnouncer();

        Assert.Equal("Push | [Trường A] Lịch học", announcer.Announce("Lịch học"));
    }

    [Fact]
    public void Push_TruncatesLongMessageIncludingPrefix()
    {
        var announcer = new PushAnnouncer();

        string result = announcer.Announce("123456789012345678901234567890");

        Assert.Equal("Push | [Trường A] 123456789012345678…", result);
    }
}
