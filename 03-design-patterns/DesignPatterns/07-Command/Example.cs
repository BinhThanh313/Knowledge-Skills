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
    private string? oldTitle;

    public RenameCommand(Lesson lesson, string newTitle)
    {
        this.lesson = lesson;
        this.newTitle = newTitle;
    }

    public void Execute()
    {
        oldTitle = lesson.Title;
        lesson.Title = newTitle;
    }

    public void Undo()
    {
        if (oldTitle is null)
            throw new InvalidOperationException("Chưa đổi tên.");

        lesson.Title = oldTitle;
        oldTitle = null;
    }
}

public static class Example
{
    public static string Run()
    {
        var lesson = new Lesson("A");
        var edit = new RenameCommand(lesson, "B");
        edit.Execute();
        string titleAfterChange = lesson.Title;
        edit.Undo();
        return $"Sau đổi tên {titleAfterChange} | Sau hoàn tác {lesson.Title}";
    }
}
