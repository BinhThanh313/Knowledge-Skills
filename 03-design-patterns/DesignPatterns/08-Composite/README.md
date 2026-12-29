[← Danh sách 10 bài](../../README.md)

# 08 · Composite — Tính thời lượng khóa học

Một khóa học có thể chứa video và chương con. Làm sao lấy tổng số phút khi chưa biết có bao nhiêu cấp?

![Tính thời lượng khóa học. Khóa học, Tổng 15 phút. Video mở đầu, 5 phút. Chương 1, 10 phút. Video thực hành, 10 phút](diagram.svg)

## 1. Chạy ví dụ và đọc unit test

Mở terminal tại thư mục chứa `DesignPatterns.sln`.

```sh
dotnet run --project DesignPatterns -- 8
dotnet test --filter "FullyQualifiedName~.Composite.ExampleTests"
```

Bắt đầu ở `Example.Run()` trong [Example.cs](Example.cs). `Video` là nút lá. `Section` là nút chứa nhiều mục. Cả hai đều có `Minutes()`. Khi gặp một chương con, hàm gọi tiếp `Minutes()` của chương đó. Dữ liệu được tổ chức thành cây, tránh thêm chương vào chính nó.

Xem [ExampleTests.cs](../../DesignPatterns.Tests/08-Composite/ExampleTests.cs). So sánh chương trống và chương lồng nhau. Đặt điểm dừng ở vòng lặp để xem hàm đi qua từng mục.

## 2. Tìm cùng ý tưởng trong .NET

Trong [InDotNet.cs](InDotNet.cs), `JsonObject`, `JsonArray` và `JsonValue` dùng chung lớp gốc `JsonNode`. Gọi `ToJsonString()` trên nút gốc để xuất cả cây.

Đọc thêm trên Microsoft Learn về [`JsonNode`](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonnode?view=net-10.0).

## 3. Bài tập nâng cao

Thêm `Practice` gồm nhiều lượt thực hành có cùng thời lượng. Mỗi lượt dài ít nhất một phút và phải có ít nhất một lượt. Có thể đặt hoạt động này trong bất kỳ chương nào.

1. Đọc [ExerciseTests.cs](../../DesignPatterns.Tests/08-Composite/ExerciseTests.cs) để biết kết quả cần đạt.
2. Tự viết `Practice` triển khai `IContent`, giữ nguyên `Section`.
3. Chạy riêng test của bài tập. [Exercise.cs](Exercise.cs) chứa lời giải tham khảo.

```sh
dotnet test --filter "FullyQualifiedName~.Composite.ExerciseTests"
```

**Tự kiểm tra** — Thêm test cho hai lượt thực hành 7 phút nằm trong một chương con cùng một video 4 phút.
