[← Danh sách 10 bài](../../README.md)

# 05 · Factory Method — Chọn kênh gửi thông báo

Mọi thông báo đều cần gắn tiền tố tên trường. Từng khoa được chọn kênh gửi riêng. Các kênh trong bài chỉ tạo chuỗi minh họa, không gửi tin thật.

![Chọn kênh gửi thông báo. Có lịch học mới, Announcer.Announce. Tạo kênh gửi, CreateChannel(). EmailAnnouncer, Tạo EmailChannel. SmsAnnouncer, Tạo SmsChannel](diagram.svg)

## 1. Chạy ví dụ và đọc unit test

Mở terminal tại thư mục chứa `DesignPatterns.sln`.

```sh
dotnet run --project DesignPatterns -- 5
dotnet test --filter "FullyQualifiedName~.FactoryMethod.ExampleTests"
```

Bắt đầu ở `Example.Run()` trong [Example.cs](Example.cs). Trong `Announce`, lớp cha gọi `CreateChannel()` để lấy một `IChannel`. Lớp con quyết định đối tượng cụ thể. Phần thêm tiền tố chỉ viết một lần.

Xem [ExampleTests.cs](../../DesignPatterns.Tests/05-FactoryMethod/ExampleTests.cs). Đọc hai kết quả mong đợi. Chúng có cùng tiền tố trường nhưng khác kênh.

## 2. Tìm cùng ý tưởng trong .NET

Trong [InDotNet.cs](InDotNet.cs), lớp con của `XmlDocument` ghi đè phiên bản `CreateElement` có ba tham số để gắn thêm thuộc tính cho phần tử vừa tạo. Hãy xem kết quả khi gọi phiên bản chỉ nhận tên.

Đọc thêm trên Microsoft Learn về [`XmlDocument.CreateElement`](https://learn.microsoft.com/en-us/dotnet/api/system.xml.xmldocument.createelement?view=net-10.0).

## 3. Bài tập nâng cao

Thêm kênh `PushChannel` và lớp `PushAnnouncer`. Nội dung được giữ nguyên nếu dài tối đa 30 ký tự, tính cả tiền tố trường. Nếu dài hơn thì lấy 29 ký tự đầu và thêm dấu … . Dùng văn bản tiếng Việt thông thường trong bài này.

1. Đọc [ExerciseTests.cs](../../DesignPatterns.Tests/05-FactoryMethod/ExerciseTests.cs) để biết kết quả cần đạt.
2. Thử viết hai lớp trên mà không sửa `Announcer.Announce`.
3. Chạy riêng test của bài tập. [Exercise.cs](Exercise.cs) chứa lời giải tham khảo.

```sh
dotnet test --filter "FullyQualifiedName~.FactoryMethod.ExerciseTests"
```

**Tự kiểm tra** — Viết thêm test cho thông báo vừa đủ 30 ký tự sau khi thêm tiền tố.
