[← Danh sách 10 bài](../../README.md)

# 09 · Iterator — Lật thẻ ôn tập theo thứ tự

Học viên lật từng thẻ từ mới nhất về cũ nhất. Màn hình chỉ cần biết thẻ tiếp theo là gì. Bộ thẻ tự quyết định cách duyệt.

![Lật thẻ ôn tập theo thứ tự. Thứ tự thêm, A, B, C. NewestFirst(), Duyệt từ cuối về đầu. Thứ tự ôn, C, B, A](diagram.svg)

## 1. Chạy ví dụ và đọc unit test

Mở terminal tại thư mục chứa `DesignPatterns.sln`.

```sh
dotnet run --project DesignPatterns -- 9
dotnet test --filter "FullyQualifiedName~.Iterator.ExampleTests"
```

Bắt đầu ở `Example.Run()` trong [Example.cs](Example.cs). Trong vòng lặp, `yield return` trả một thẻ và tạm dừng. Lần duyệt tiếp theo chạy từ vị trí đó. Danh sách gốc vẫn giữ thứ tự ban đầu.

Xem [ExampleTests.cs](../../DesignPatterns.Tests/09-Iterator/ExampleTests.cs). Kiểm tra thứ tự C, B, A và trường hợp chưa có thẻ nào.

## 2. Tìm cùng ý tưởng trong .NET

Trong [InDotNet.cs](InDotNet.cs), `GetEnumerator()` trả đối tượng duyệt. `MoveNext()` chuyển sang mục kế tiếp và `Current` đọc mục hiện tại. Vòng lặp `foreach` xử lý các thao tác này giúp bạn.

Đọc thêm trên Microsoft Learn về [`IEnumerable<T>.GetEnumerator`](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1.getenumerator?view=net-10.0).

## 3. Bài tập nâng cao

Viết `Review.UniqueNewestFirst(deck, limit)` trả tối đa `limit` thẻ mới nhất, bỏ thẻ trùng tên, không phân biệt chữ hoa thường. Giữ cách viết của thẻ mới hơn. Giới hạn bằng 0 trả về dãy rỗng, giá trị âm báo lỗi khi duyệt.

1. Đọc [ExerciseTests.cs](../../DesignPatterns.Tests/09-Iterator/ExerciseTests.cs) để biết kết quả cần đạt.
2. Dùng `yield return` và một `HashSet<string>` ghi tên các thẻ đã gặp.
3. Chạy riêng test của bài tập. [Exercise.cs](Exercise.cs) chứa lời giải tham khảo.

```sh
dotnet test --filter "FullyQualifiedName~.Iterator.ExerciseTests"
```

**Tự kiểm tra** — Điều gì xảy ra với kết quả khi giới hạn lớn hơn số tên khác nhau trong bộ thẻ?
