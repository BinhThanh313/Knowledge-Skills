using DesignPatterns.Command;

namespace DesignPatterns.Tests.Command;

public class ExampleTests
{
    [Fact]
    public void Execute_ChangesTitle()
    {
        var lesson = new Lesson("A");
        var edit = new RenameCommand(lesson, "B");

        edit.Execute();

        Assert.Equal("B", lesson.Title);
    }

    [Fact]
    public void Undo_BringsBackLastTitle()
    {
        var lesson = new Lesson("A");
        var edit = new RenameCommand(lesson, "B");
        lesson.Title = "Bản nháp";

        edit.Execute();
        edit.Undo();

        Assert.Equal("Bản nháp", lesson.Title);
    }
}
