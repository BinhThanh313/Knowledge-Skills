using DesignPatterns.Observer;

namespace DesignPatterns.Tests.Observer;

public class ExerciseTests
{
    [Fact]
    public void FollowTwice_GetOneMessage()
    {
        var course = new Course();
        var inbox = new LessonInbox(course);
        inbox.Follow();
        inbox.Follow();

        course.PostLesson("A");

        Assert.Equal("A", Assert.Single(inbox.Messages));
    }

    [Fact]
    public void FollowAgain_GetNewMessagesOnly()
    {
        var course = new Course();
        var inbox = new LessonInbox(course);
        inbox.Follow();
        course.PostLesson("A");
        inbox.Unfollow();
        course.PostLesson("B");
        inbox.Follow();
        course.PostLesson("C");

        Assert.Equal(new[] { "A", "C" }, inbox.Messages);
    }
}
