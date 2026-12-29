namespace DesignPatterns.Command;

public class Lesson
{
    public string Title { get; set; }

    public Lesson(string title)
    {
        Title = title;
    }
}

public interface IEdit
{
    void Execute();
    void Undo();
}

public class RenameCommand : IEdit
{
    private readonly Lesson lesson;
    private readonly string newTitle;
    private string? previousTitle;

    public RenameCommand(Lesson lesson, string newTitle)
    {
        this.lesson = lesson;
        this.newTitle = newTitle;
    }

    public void Execute()
    {
        previousTitle = lesson.Title;
        lesson.Title = newTitle;
    }

    public void Undo()
    {
        if (previousTitle is null)
            throw new InvalidOperationException("Chưa đổi tên.");

        lesson.Title = previousTitle;
        previousTitle = null;
    }
}

public static class Example
{
    public static string Run()
    {
        var lesson = new Lesson("A");
        var command = new RenameCommand(lesson, "B");
        command.Execute();
        string afterRename = lesson.Title;
        command.Undo();
        return $"Sau đổi tên {afterRename} | Sau hoàn tác {lesson.Title}";
    }
}
