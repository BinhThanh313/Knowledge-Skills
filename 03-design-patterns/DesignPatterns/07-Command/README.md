[← Danh sách 10 bài](../../README.md)

# 07 · Command — Đổi tên và hoàn tác

Trình soạn bài có nút đổi tên và nút hoàn tác. Mỗi lần đổi tên cần nhớ tên cũ để có thể khôi phục chính xác.

![Đổi tên và hoàn tác. Bài học, Tên ban đầu “A”. RenameCommand, Execute → “B”. Hoàn tác, Undo → “A”](diagram.svg)

## 1. Chạy ví dụ và đọc unit test

Mở terminal tại thư mục chứa `DesignPatterns.sln`.

```sh
dotnet run --project DesignPatterns -- 7
dotnet test --filter "FullyQualifiedName~.Command.ExampleTests"
```

Bắt đầu ở `Example.Run()` trong [Example.cs](Example.cs). `RenameCommand` giữ bài học, tên mới và tên cũ. Chỉ khi chạy `Execute` mới ghi lại tên cũ. Mỗi đối tượng lệnh trong ví dụ đại diện cho một lần đổi tên.

Xem [ExampleTests.cs](../../DesignPatterns.Tests/07-Command/ExampleTests.cs). Test kiểm tra riêng thời điểm sau khi đổi tên và sau khi hoàn tác.

## 2. Tìm cùng ý tưởng trong .NET

Trong [InDotNet.cs](InDotNet.cs), `PrintCommand` cho biết có thể thực hiện lệnh qua `CanExecute` và thực hiện qua `Execute`. Phần hoàn tác do chương trình tự thiết kế. `ICommand` không định nghĩa `Undo`.

Đọc thêm trên Microsoft Learn về [`ICommand`](https://learn.microsoft.com/en-us/dotnet/api/system.windows.input.icommand?view=net-10.0).

## 3. Bài tập nâng cao

Viết `CommandHistory` lưu các lần đổi tên vào `Stack`. Hoàn tác lần gần nhất trước. Khi không còn lệnh, `UndoLast` trả về `false`. Dùng một đối tượng lệnh mới cho mỗi thao tác.

1. Đọc [ExerciseTests.cs](../../DesignPatterns.Tests/07-Command/ExerciseTests.cs) để biết kết quả cần đạt.
2. Viết lại `Run` và `UndoLast`. Đọc tên theo từng bước A → B → C → B → A.
3. Chạy riêng test của bài tập. [Exercise.cs](Exercise.cs) chứa lời giải tham khảo.

```sh
dotnet test --filter "FullyQualifiedName~.Command.ExerciseTests"
```

**Tự kiểm tra** — Nếu người dùng hoàn tác một lần rồi đổi sang tên D, thao tác hoàn tác tiếp theo cần đưa bài về tên nào?
