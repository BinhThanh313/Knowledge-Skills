namespace DesignPatterns.Command;

#region Lời giải tham khảo

public class CommandHistory
{
    private readonly Stack<IEdit> history = new();

    public void Run(IEdit edit)
    {
        edit.Execute();
        history.Push(edit);
    }

    public bool UndoLast()
    {
        if (history.Count == 0)
            return false;

        IEdit edit = history.Pop();
        edit.Undo();
        return true;
    }
}

#endregion

#region Ngày 1 – Cơ bản
// Đề bài: Xây dựng bộ điều khiển quạt điện có hai lệnh tăng tốc độ và giảm tốc độ (giới hạn từ mức 0 đến 3).

public class Fan
{
    public int Speed { get; private set; }

    public void Increase()
    {
        if (Speed < 3)
            Speed++;
    }

    public void Decrease()
    {
        if (Speed > 0)
            Speed--;
    }
}

public interface IFanCommand
{
    void Execute();
}

public class SpeedUpCommand : IFanCommand
{
    private readonly Fan fan;

    public SpeedUpCommand(Fan fan)
    {
        this.fan = fan;
    }

    public void Execute() => fan.Increase();
}

public class SpeedDownCommand : IFanCommand
{
    private readonly Fan fan;

    public SpeedDownCommand(Fan fan)
    {
        this.fan = fan;
    }

    public void Execute() => fan.Decrease();
}

public class FanRemote
{
    public void Press(IFanCommand command) => command.Execute();
}

#endregion

#region Ngày 2 – Trung bình
// Đề bài: Xây dựng tài khoản ngân hàng hỗ trợ lệnh nạp tiền, rút tiền (không cho âm số dư) và hoàn tác giao dịch gần nhất.

#endregion

#region Ngày 3 – Nâng cao
// Đề bài: Xây dựng trình soạn thảo văn bản đơn giản gồm các lệnh chèn chữ, xóa đoạn, thay thế chuỗi; hỗ trợ Undo/Redo nhiều bước và gộp nhiều lệnh thành một Macro chạy liên tiếp.

#endregion
