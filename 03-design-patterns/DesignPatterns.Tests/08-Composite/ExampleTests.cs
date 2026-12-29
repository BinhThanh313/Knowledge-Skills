using DesignPatterns.Composite;

namespace DesignPatterns.Tests.Composite;

public class ExampleTests
{
    [Fact]
    public void EmptySection_HasZeroMinutes()
    {
        Assert.Equal(0, new Section().Minutes());
    }

    [Fact]
    public void Course_IncludesNestedSections()
    {
        var chapter = new Section();
        chapter.Add(new Video(10));
        var course = new Section();
        course.Add(new Video(5));
        course.Add(chapter);

        Assert.Equal(15, course.Minutes());
    }
}
