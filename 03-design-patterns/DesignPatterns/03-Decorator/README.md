[← Danh sách 10 bài](../../README.md)

# 03 · Decorator — Thêm tùy chọn cho cà phê

Khách có thể thêm sữa một lần hoặc hai lần. Làm sao tính giá từng món mà vẫn giữ được ly cà phê gốc?

![Thêm tùy chọn cho cà phê. Cà phê đen, 20.000 đ. Thêm sữa, Cộng 5.000 đ. Cà phê sữa, 25.000 đ](diagram.svg)

## 1. Chạy ví dụ và đọc unit test

Mở terminal tại thư mục chứa `DesignPatterns.sln`.

```sh
dotnet run --project DesignPatterns -- 3
dotnet test --filter "FullyQualifiedName~.Decorator.ExampleTests"
```

Bắt đầu ở `Example.Run()` trong [Example.cs](Example.cs). Đọc `WithMilk.Price()`. Lớp này vừa là một `IDrink`, vừa giữ một `IDrink` ở bên trong. Nó gọi giá cũ rồi cộng tiền sữa.

Xem [ExampleTests.cs](../../DesignPatterns.Tests/03-Decorator/ExampleTests.cs). Test thứ hai bọc cùng một đồ uống hai lần. Hãy dự đoán giá trước khi chạy.

## 2. Tìm cùng ý tưởng trong .NET

Trong [InDotNet.cs](InDotNet.cs), `BufferedStream` bọc một `MemoryStream`. Cả hai đều là `Stream`. Lớp bọc thêm bộ đệm, còn `Flush()` đẩy dữ liệu xuống luồng bên trong.

Đọc thêm trên Microsoft Learn về [`BufferedStream`](https://learn.microsoft.com/en-us/dotnet/api/system.io.bufferedstream?view=net-10.0).

## 3. Bài tập nâng cao

Thêm `WithIceCream` giá 8.000 đ. Khi khách chọn cả sữa và kem, hai cách bọc phải cho cùng giá. Kiểm tra ly gốc vẫn có giá 20.000 đ.

1. Đọc [ExerciseTests.cs](../../DesignPatterns.Tests/03-Decorator/ExerciseTests.cs) để biết kết quả cần đạt.
2. Tự viết lớp `WithIceCream` theo giao diện `IDrink`.
3. Chạy riêng test của bài tập. [Exercise.cs](Exercise.cs) chứa lời giải tham khảo.

```sh
dotnet test --filter "FullyQualifiedName~.Decorator.ExerciseTests"
```

**Tự kiểm tra** — Nếu thêm mã giảm 10% thì áp dụng giảm giá trước hay sau khi thêm sữa sẽ cho kết quả gì?
