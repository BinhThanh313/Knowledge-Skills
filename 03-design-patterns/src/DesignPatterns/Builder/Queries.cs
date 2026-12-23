namespace DesignPatterns.Builder;

/// <summary>
/// Sinh câu SELECT đơn giản. Chuỗi truyền vào được ghép thẳng vào SQL, nên chỉ dùng với chuỗi do
/// lập trình viên viết; giá trị người dùng nhập phải đi qua tham số (ví dụ Where("Id = @id")).
/// </summary>
public sealed class QueryBuilder
{
    private readonly List<string> _columns = [];
    private readonly List<string> _conditions = [];
    private readonly List<string> _orderings = [];
    private string? _table;
    private int? _limit;

    public QueryBuilder Select(params string[] columns)
    {
        _columns.AddRange(columns);
        return this;
    }

    public QueryBuilder From(string table)
    {
        _table = table;
        return this;
    }

    public QueryBuilder Where(string condition)
    {
        _conditions.Add(condition);
        return this;
    }

    public QueryBuilder OrderBy(string column, bool desc = false)
    {
        _orderings.Add(desc ? $"{column} DESC" : column);
        return this;
    }

    public QueryBuilder Limit(int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);
        _limit = count;
        return this;
    }

    public string Build()
    {
        if (string.IsNullOrWhiteSpace(_table)) throw new InvalidOperationException("Thiếu From.");

        var clauses = new List<string> { $"SELECT {FormatColumns()}", $"FROM {_table}" };
        if (_conditions.Count > 0) clauses.Add($"WHERE {FormatConditions()}");
        if (_orderings.Count > 0) clauses.Add($"ORDER BY {string.Join(", ", _orderings)}");
        if (_limit is not null) clauses.Add($"LIMIT {_limit}");
        return string.Join(" ", clauses);
    }

    private string FormatColumns() => _columns.Count > 0 ? string.Join(", ", _columns) : "*";

    // Bọc ngoặc khi có nhiều điều kiện, vì AND được tính trước OR.
    private string FormatConditions() =>
        _conditions.Count == 1 ? _conditions[0] : string.Join(" AND ", _conditions.Select(condition => $"({condition})"));
}

public interface IFromStep
{
    IQueryStep From(string table);
}

public interface IQueryStep
{
    IQueryStep Where(string condition);
    IQueryStep OrderBy(string column, bool desc = false);
    IQueryStep Limit(int count);
    string Build();
}

/// <summary>Step Builder: Select chỉ trả <see cref="IFromStep"/>, nên quên From là lỗi biên dịch.</summary>
public sealed class StepQueryBuilder : IFromStep, IQueryStep
{
    private readonly QueryBuilder _query = new();

    private StepQueryBuilder() { }

    public static IFromStep Select(params string[] columns)
    {
        var builder = new StepQueryBuilder();
        builder._query.Select(columns);
        return builder;
    }

    public IQueryStep From(string table)
    {
        _query.From(table);
        return this;
    }

    public IQueryStep Where(string condition)
    {
        _query.Where(condition);
        return this;
    }

    public IQueryStep OrderBy(string column, bool desc = false)
    {
        _query.OrderBy(column, desc);
        return this;
    }

    public IQueryStep Limit(int count)
    {
        _query.Limit(count);
        return this;
    }

    public string Build() => _query.Build();
}
