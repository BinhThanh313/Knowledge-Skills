# Template Method: bài tập nâng cao

Xây `DataImporter<T>` với template method `Import(string source)`: `Read` → `Parse` → `Validate` → `Save` → `OnCompleted` (hook).
- Viết `CsvCustomerImporter`, `JsonProductImporter`; `Validate` mặc định bỏ bản ghi `null`.
- Không còn bản ghi hợp lệ thì không gọi `Save`; trả `ImportResult` (đọc / hợp lệ / lỗi).
- Viết unit test kiểm tra thứ tự gọi các bước (dùng spy), trường hợp rỗng và từng importer.

<details>
<summary>Lời giải</summary>

- Code: [`Importers.cs`](Importers.cs)
- Test: [`ImporterTests.cs`](ImporterTests.cs)

```csharp
public ImportResult Import(string source)
{
    var rawRecords = Read(source);
    var records = rawRecords.Select(Parse).ToList();
    var validRecords = KeepValid(records);

    if (validRecords.Count > 0) Save(validRecords);

    var result = new ImportResult(rawRecords.Count, validRecords.Count, rawRecords.Count - validRecords.Count);
    OnCompleted(result);
    return result;
}
```

Điểm cần chú ý:
- `Import` không `virtual`, nên lớp con không thể bỏ bước `Validate` hay đổi thứ tự.
- Importer nhận hàm đọc file (`Func<string, string>`) và `IRecordStore<T>` qua constructor, nhờ vậy test không cần file hay database.
- Một bản ghi hỏng được tính vào `Failed`, không làm dừng cả lần import.
- Override `Validate` gọi lại `base.Validate` để giữ quy tắc bỏ `null` của lớp cha (LSP).

</details>
