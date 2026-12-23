namespace DesignPatterns.Builder;

public sealed record Email(string To, IReadOnlyList<string> Cc, string Subject, string Body, bool IsHighPriority);

public sealed class EmailBuilder
{
    public const string DefaultSubject = "(không tiêu đề)";

    private readonly List<string> _cc = [];
    private string? _to;
    private string _subject = DefaultSubject;
    private string _body = "";
    private bool _isHighPriority;

    public EmailBuilder To(string address)
    {
        _to = address;
        return this;
    }

    public EmailBuilder Cc(string address)
    {
        _cc.Add(address);
        return this;
    }

    public EmailBuilder Subject(string subject)
    {
        _subject = subject;
        return this;
    }

    public EmailBuilder Body(string body)
    {
        _body = body;
        return this;
    }

    public EmailBuilder HighPriority()
    {
        _isHighPriority = true;
        return this;
    }

    public Email Build()
    {
        if (string.IsNullOrWhiteSpace(_to)) throw new InvalidOperationException("Thiếu người nhận.");

        // Chép danh sách Cc để email đã tạo không đổi khi builder được dùng tiếp.
        return new Email(_to, [.. _cc], _subject, _body, _isHighPriority);
    }
}
