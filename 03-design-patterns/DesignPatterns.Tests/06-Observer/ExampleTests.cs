using DesignPatterns.Observer;

namespace DesignPatterns.Tests.Observer;

public class ExampleTests
{
    [Fact]
    public void NewLesson_BothStudentsGetIt()
    {
        var course = new Course();
        var an = new List<string>();
        var binh = new List<string>();
        course.NewLesson += an.Add;
        course.NewLesson += binh.Add;

        course.PostLesson("Strategy");

        Assert.Equal("Strategy", Assert.Single(an));
        Assert.Equal("Strategy", Assert.Single(binh));
    }

    [Fact]
    public void Unfollow_StopsMessages()
    {
        var course = new Course();
        var inbox = new List<string>();
        course.NewLesson += inbox.Add;
        course.NewLesson -= inbox.Add;

        course.PostLesson("Strategy");

        Assert.Empty(inbox);
    }
}
