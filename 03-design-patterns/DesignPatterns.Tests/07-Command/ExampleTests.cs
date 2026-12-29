using DesignPatterns.Command;

namespace DesignPatterns.Tests.Command;

public class ExampleTests
{
    [Fact]
    public void Execute_ChangesTitle()
    {
        var lesson = new Lesson("A");
        var command = new RenameCommand(lesson, "B");

        command.Execute();

        Assert.Equal("B", lesson.Title);
    }

    [Fact]
    public void Undo_RestoresTitleAtExecutionTime()
    {
        var lesson = new Lesson("A");
        var command = new RenameCommand(lesson, "B");
        lesson.Title = "Bản nháp";

        command.Execute();
        command.Undo();

        Assert.Equal("Bản nháp", lesson.Title);
    }
}
