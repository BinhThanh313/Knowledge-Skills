using System.Windows.Input;

namespace DesignPatterns.Command;

public class PrintCommand : ICommand
{
    public event EventHandler? CanExecuteChanged;
    public bool Enabled { get; private set; } = true;
    public string Output { get; private set; } = "";

    public bool CanExecute(object? parameter) => Enabled;

    public void Execute(object? parameter)
    {
        if (!CanExecute(parameter))
            return;

        Output = $"Đã in {parameter}";
        Enabled = false;
        CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}

public static class InDotNet
{
    public static string Run()
    {
        var command = new PrintCommand();
        command.Execute("bài 7");
        return command.Output;
    }
}
