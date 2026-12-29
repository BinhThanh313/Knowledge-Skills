using DesignPatterns.Observer;

namespace DesignPatterns.Tests.Observer;

public class ExampleTests
{
    [Fact]
    public void Publish_NotifiesBothStudents()
    {
        var course = new Course();
        var an = new List<string>();
        var binh = new List<string>();
        course.LessonPublished += an.Add;
        course.LessonPublished += binh.Add;

        course.Publish("Strategy");

        Assert.Equal("Strategy", Assert.Single(an));
        Assert.Equal("Strategy", Assert.Single(binh));
    }

    [Fact]
    public void Unsubscribe_StopsNotifications()
    {
        var course = new Course();
        var inbox = new List<string>();
        course.LessonPublished += inbox.Add;
        course.LessonPublished -= inbox.Add;

        course.Publish("Strategy");

        Assert.Empty(inbox);
    }
}
