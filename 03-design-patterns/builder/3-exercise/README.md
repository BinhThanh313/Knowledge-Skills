# Builder: bài tập nâng cao

Viết `QueryBuilder` sinh câu SQL đơn giản:
- Các hàm `Select(params string[])`, `From(string)`, `Where(string)`, `OrderBy(string, bool desc = false)`, `Limit(int)`.
- `Build()` trả đúng thứ tự `SELECT ... FROM ... WHERE ... ORDER BY ... LIMIT ...` bất kể thứ tự gọi; nhiều `Where` nối bằng `AND`.
- Không `Select` mặc định `SELECT *`; thiếu `From` ném exception; `Limit <= 0` ném `ArgumentOutOfRangeException`.
- Viết unit test cho từng quy tắc; mở rộng Step Builder dùng interface ép gọi `From` trước `Build`.

<details>
<summary>Lời giải</summary>

- Code: [`Queries.cs`](Queries.cs)
- Test: [`QueryTests.cs`](QueryTests.cs)

```csharp
public string Build()
{
    if (string.IsNullOrWhiteSpace(_table)) throw new InvalidOperationException("Thiếu From.");

    var clauses = new List<string> { $"SELECT {FormatColumns()}", $"FROM {_table}" };
    if (_conditions.Count > 0) clauses.Add($"WHERE {FormatConditions()}");
    if (_orderings.Count > 0) clauses.Add($"ORDER BY {string.Join(", ", _orderings)}");
    if (_limit is not null) clauses.Add($"LIMIT {_limit}");
    return string.Join(" ", clauses);
}
```

Điểm cần chú ý:
- Mỗi bước chỉ lưu dữ liệu, còn thứ tự câu SQL do `Build()` quyết định, nên gọi bước nào trước cũng được.
- Nhiều `Where` được bọc ngoặc: `(a OR b) AND (c)`. Không bọc thì `AND` chạy trước `OR` và câu lệnh sai nghĩa.
- `StepQueryBuilder.Select(...)` trả `IFromStep` chỉ có `From`, nên quên `From` là lỗi biên dịch thay vì lỗi lúc chạy.
- Builder ghép chuỗi trực tiếp, không chống SQL injection. Giá trị người dùng nhập phải dùng tham số: `Where("Id = @id")`.

</details>
