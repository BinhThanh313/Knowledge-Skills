[← Danh sách 10 bài](../../README.md)

# 06 · Observer — Báo khi có bài học mới

Khi giáo viên đăng bài, học viên đang theo dõi khóa học đều nhận được tên bài. Học viên có thể ngừng theo dõi bất cứ lúc nào.

![Báo khi có bài học mới. Giáo viên, Đăng bài Strategy. Khóa học, LessonPublished. An, Nhận tên bài. Bình, Nhận tên bài](diagram.svg)

## 1. Chạy ví dụ và đọc unit test

Mở terminal tại thư mục chứa `DesignPatterns.sln`.

```sh
dotnet run --project DesignPatterns -- 6
dotnet test --filter "FullyQualifiedName~.Observer.ExampleTests"
```

Bắt đầu ở `Example.Run()` trong [Example.cs](Example.cs). Toán tử `+=` đăng ký một hàm nhận tin. `Publish` phát sự kiện cho các hàm đang đăng ký. Dùng `-=` với chính hàm đã đăng ký để ngừng nhận.

Xem [ExampleTests.cs](../../DesignPatterns.Tests/06-Observer/ExampleTests.cs). Test đầu kiểm tra hai người cùng nhận tin. Test sau kiểm tra người đã hủy đăng ký.

## 2. Tìm cùng ý tưởng trong .NET

Trong [InDotNet.cs](InDotNet.cs), `LessonProgress` báo cho nơi hiển thị khi thuộc tính `Percent` thay đổi. Gán cùng một giá trị hai lần sẽ chỉ phát sự kiện một lần.

Đọc thêm trên Microsoft Learn về [`INotifyPropertyChanged`](https://learn.microsoft.com/en-us/dotnet/api/system.componentmodel.inotifypropertychanged?view=net-10.0).

## 3. Bài tập nâng cao

Viết `LessonInbox` nhận thông báo từ một khóa học. Gọi `Follow` nhiều lần vẫn chỉ nhận một bản tin, gọi `Unfollow` sẽ dừng nhận. Sau đó có thể theo dõi lại.

1. Đọc [ExerciseTests.cs](../../DesignPatterns.Tests/06-Observer/ExerciseTests.cs) để biết kết quả cần đạt.
2. Viết lại `Follow` và `Unfollow`. Dùng cùng một hàm nhận tin cho cả hai thao tác.
3. Chạy riêng test của bài tập. [Exercise.cs](Exercise.cs) chứa lời giải tham khảo.

```sh
dotnet test --filter "FullyQualifiedName~.Observer.ExerciseTests"
```

**Tự kiểm tra** — Thử tạo hai hộp thư và cho một hộp hủy đăng ký. Hộp còn lại cần nhận được gì?
