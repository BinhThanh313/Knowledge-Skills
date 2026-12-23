namespace DesignPatterns.ChainOfResponsibility;

/// <summary>Handler: duyệt nếu trong hạn mức, nếu không thì chuyển cho người kế tiếp.</summary>
public abstract class Approver(string title, decimal limit)
{
    public const string Rejected = "Từ chối";

    private Approver? _next;

    /// <summary>Trả về <paramref name="next"/> để nối tiếp: a.SetNext(b).SetNext(c).</summary>
    public Approver SetNext(Approver next)
    {
        _next = next;
        return next;
    }

    public string Handle(decimal amount)
    {
        if (amount <= limit) return title;
        return _next?.Handle(amount) ?? Rejected;
    }
}

public sealed class TeamLead() : Approver("Trưởng nhóm", 1_000_000m);

public sealed class Manager() : Approver("Trưởng phòng", 10_000_000m);

public sealed class Director() : Approver("Giám đốc", 50_000_000m);
