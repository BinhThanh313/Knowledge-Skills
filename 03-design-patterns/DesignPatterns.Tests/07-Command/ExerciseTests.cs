using DesignPatterns.Command;

namespace DesignPatterns.Tests.Command;

public class ExerciseTests
{
    [Fact]
    public void Undo_UsesReverseOrder()
    {
        var lesson = new Lesson("A");
        var history = new CommandHistory();
        history.Run(new RenameCommand(lesson, "B"));
        history.Run(new RenameCommand(lesson, "C"));

        Assert.Equal("C", lesson.Title);
        Assert.True(history.UndoLast());
        Assert.Equal("B", lesson.Title);
        Assert.True(history.UndoLast());
        Assert.Equal("A", lesson.Title);
        Assert.False(history.UndoLast());
    }

    [Fact]
    public void EmptyHistory_HasNothingToUndo()
    {
        var history = new CommandHistory();

        Assert.False(history.UndoLast());
    }
}
