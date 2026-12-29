[← Danh sách 10 bài](../../README.md)

# 10 · Template Method — Chấm bài theo quy trình chung

Bài trắc nghiệm và bài điền số đều cần bỏ khoảng trắng, so đáp án rồi trả điểm. Chỉ quy tắc so sánh thay đổi.

![Chấm bài theo quy trình chung. Chuẩn hóa, “  b  ” → “b”. So với đáp án, “b” bằng “B”. Trả điểm, Đúng → 10 điểm](diagram.svg)

## 1. Chạy ví dụ và đọc unit test

Mở terminal tại thư mục chứa `DesignPatterns.sln`.

```sh
dotnet run --project DesignPatterns -- 10
dotnet test --filter "FullyQualifiedName~.TemplateMethod.ExampleTests"
```

Bắt đầu ở `Example.Run()` trong [Example.cs](Example.cs). `Grader.Grade` giữ thứ tự các bước. Lớp con chỉ viết `Matches` để quyết định câu trả lời có đúng hay không. Khác với Strategy ở bài 1, điểm thay đổi ở đây được triển khai bằng kế thừa.

Xem [ExampleTests.cs](../../DesignPatterns.Tests/10-TemplateMethod/ExampleTests.cs). Test đưa vào khoảng trắng và chữ thường để kiểm tra cả bước chuẩn hóa lẫn cách so sánh.

## 2. Tìm cùng ý tưởng trong .NET

Trong [InDotNet.cs](InDotNet.cs), `Add` gọi đến phương thức có thể ghi đè `InsertItem`. Lớp con bổ sung bước xử lý tên bài trước khi gọi `base.InsertItem`. Hãy thử thêm một tên chỉ có khoảng trắng.

Đọc thêm trên Microsoft Learn về [`Collection<T>.InsertItem`](https://learn.microsoft.com/en-us/dotnet/api/system.collections.objectmodel.collection-1.insertitem?view=net-10.0).

## 3. Bài tập nâng cao

Viết `NumberGrader` để so sánh hai số nguyên. Chấp nhận 007 bằng 7 và -02 bằng -2. Dữ liệu sai định dạng nhận 0 điểm. Giữ nguyên `Grade` của lớp cha.

1. Đọc [ExerciseTests.cs](../../DesignPatterns.Tests/10-TemplateMethod/ExerciseTests.cs) để biết kết quả cần đạt.
2. Viết lại `Matches` bằng `int.TryParse` cho cả hai giá trị.
3. Chạy riêng test của bài tập. [Exercise.cs](Exercise.cs) chứa lời giải tham khảo.

```sh
dotnet test --filter "FullyQualifiedName~.TemplateMethod.ExerciseTests"
```

**Tự kiểm tra** — Tại sao hai chuỗi cùng sai định dạng, ví dụ “abc” và “abc”, vẫn phải nhận 0 điểm?
