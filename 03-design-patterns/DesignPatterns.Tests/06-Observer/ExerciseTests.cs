using DesignPatterns.Observer;

namespace DesignPatterns.Tests.Observer;

public class ExerciseTests
{
    [Fact]
    public void FollowTwice_ReceivesOneCopy()
    {
        var course = new Course();
        var inbox = new LessonInbox(course);
        inbox.Follow();
        inbox.Follow();

        course.Publish("A");

        Assert.Equal("A", Assert.Single(inbox.Messages));
    }

    [Fact]
    public void FollowAgain_OnlyGetsFutureMessages()
    {
        var course = new Course();
        var inbox = new LessonInbox(course);
        inbox.Follow();
        course.Publish("A");
        inbox.Unfollow();
        course.Publish("B");
        inbox.Follow();
        course.Publish("C");

        Assert.Equal(new[] { "A", "C" }, inbox.Messages);
    }
}
