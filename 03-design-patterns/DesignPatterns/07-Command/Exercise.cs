namespace DesignPatterns.Command;

public class CommandHistory
{
    private readonly Stack<IEdit> history = new();

    public void Run(IEdit command)
    {
        command.Execute();
        history.Push(command);
    }

    public bool UndoLast()
    {
        if (history.Count == 0)
            return false;

        IEdit command = history.Pop();
        command.Undo();
        return true;
    }
}
