[← Danh sách 10 bài](../../README.md)

# 04 · Builder — Soạn một đề kiểm tra

Giáo viên đặt tên đề, thêm từng câu hỏi rồi mới phát đề. Thêm câu vào bản nháp sau đó có làm thay đổi đề đã phát không?

![Soạn một đề kiểm tra. Đặt tên đề, Địa lý. Thêm từng câu, AddQuestion × 2. Tạo đề, Build → 2 câu hỏi](diagram.svg)

## 1. Chạy ví dụ và đọc unit test

Mở terminal tại thư mục chứa `DesignPatterns.sln`.

```sh
dotnet run --project DesignPatterns -- 4
dotnet test --filter "FullyQualifiedName~.Builder.ExampleTests"
```

Bắt đầu ở `Example.Run()` trong [Example.cs](Example.cs). `AddQuestion` trả lại chính builder để có thể gọi liên tiếp. `Build` chụp lại danh sách ở thời điểm tạo đề bằng `ToArray()`.

Xem [ExampleTests.cs](../../DesignPatterns.Tests/04-Builder/ExampleTests.cs). Test lưu đề đầu tiên, thêm một câu vào bản nháp rồi kiểm tra lại số câu. Nếu dùng chung danh sách, đề cũ sẽ bị thay đổi.

## 2. Tìm cùng ý tưởng trong .NET

Trong [InDotNet.cs](InDotNet.cs), mỗi lần gọi `Append` sẽ bổ sung nội dung. `ToString()` trả ra chuỗi kết quả. Đây là ví dụ về tạo giá trị theo từng bước.

Đọc thêm trên Microsoft Learn về [`StringBuilder`](https://learn.microsoft.com/en-us/dotnet/api/system.text.stringbuilder?view=net-10.0).

## 3. Bài tập nâng cao

Tạo `BuildForExam()` để chỉ phát hành đề có tiêu đề và ít nhất hai câu hỏi có nội dung. Bỏ qua câu trống, xóa khoảng trắng ở hai đầu. Nếu không đạt, báo `InvalidOperationException`.

1. Đọc [ExerciseTests.cs](../../DesignPatterns.Tests/04-Builder/ExerciseTests.cs) để biết kết quả cần đạt.
2. Viết lại `BuildForExam()` trong phần mở rộng của `QuizBuilder`. Từ khóa `partial` cho phép chia cùng một lớp qua hai tệp.
3. Chạy riêng test của bài tập. [Exercise.cs](Exercise.cs) chứa lời giải tham khảo.

```sh
dotnet test --filter "FullyQualifiedName~.Builder.ExerciseTests"
```

**Tự kiểm tra** — Bổ sung test kiểm tra danh sách trong bản nháp vẫn giữ nguyên sau khi tạo đề thi.
