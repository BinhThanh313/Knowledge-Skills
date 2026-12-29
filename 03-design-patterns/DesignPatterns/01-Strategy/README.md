[← Danh sách 10 bài](../../README.md)

# 01 · Strategy — Tính phí giao hàng

Đơn hàng 2 kg có thể giao thường hoặc giao nhanh. Khi cửa hàng thêm cách giao mới, làm sao giữ nguyên phần thanh toán?

![Tính phí giao hàng. Đơn hàng, Khối lượng 2 kg. Checkout, Gọi IShipping.Fee(2). Giao thường, 2 × 10.000 = 20.000 đ. Giao nhanh, 2 × 15.000 = 30.000 đ](diagram.svg)

## 1. Chạy ví dụ và đọc unit test

Mở terminal tại thư mục chứa `DesignPatterns.sln`.

```sh
dotnet run --project DesignPatterns -- 1
dotnet test --filter "FullyQualifiedName~.Strategy.ExampleTests"
```

Bắt đầu ở `Example.Run()` trong [Example.cs](Example.cs). Đọc từ lời gọi `checkout.ShippingFee(...)` đến `IShipping.Fee`. Mỗi lớp tự tính giá. Đổi đối tượng truyền vào là đổi quy tắc tính phí.

Xem [ExampleTests.cs](../../DesignPatterns.Tests/01-Strategy/ExampleTests.cs). Test đầu tiên tạo đơn 2 kg, gọi hàm tính phí rồi so kết quả với 20.000. Thử sửa hệ số từ 10.000 thành 9.000, chạy lại để thấy test nào báo sai, sau đó hoàn tác.

## 2. Tìm cùng ý tưởng trong .NET

Trong [InDotNet.cs](InDotNet.cs), `Sort` nhận một hàm so sánh. Cùng một danh sách, ta có thể sắp theo giá tăng dần hoặc giảm dần bằng cách đổi hàm. Vai trò của hàm này tương tự `IShipping` trong ví dụ.

Đọc thêm trên Microsoft Learn về [`List<T>.Sort(Comparison<T>)`](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1.sort?view=net-10.0).

## 3. Bài tập nâng cao

Viết `CappedShipping` triển khai `IShipping`. Tính 12.000 đ/kg, tối đa 40.000 đ. Khối lượng bằng 0 hoặc âm phải báo `ArgumentOutOfRangeException`. Giữ nguyên `Checkout`.

1. Đọc [ExerciseTests.cs](../../DesignPatterns.Tests/01-Strategy/ExerciseTests.cs) để biết kết quả cần đạt.
2. Thử tự viết lại thân hàm `CappedShipping.Fee` từ các trường hợp 1, 3 và 4 kg.
3. Chạy riêng test của bài tập. [Exercise.cs](Exercise.cs) chứa lời giải tham khảo.

```sh
dotnet test --filter "FullyQualifiedName~.Strategy.ExerciseTests"
```

**Tự kiểm tra** — Nếu có gói giao đồng giá 25.000 đ thì bạn sẽ thêm lớp nào? Viết test cho đơn 1 kg và 10 kg.
