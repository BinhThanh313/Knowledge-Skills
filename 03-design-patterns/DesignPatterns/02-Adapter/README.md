[← Danh sách 10 bài](../../README.md)

# 02 · Adapter — Đọc nhiệt độ từ cảm biến cũ

Màn hình cần độ C. Cảm biến hiện có chỉ trả về độ F. Muốn dùng lại cả hai, bạn đặt phép đổi đơn vị ở đâu?

![Đọc nhiệt độ từ cảm biến cũ. Cảm biến cũ, Trả về 77 °F. SensorAdapter, (77 − 32) × 5 / 9. Màn hình, Đọc được 25 °C](diagram.svg)

## 1. Chạy ví dụ và đọc unit test

Mở terminal tại thư mục chứa `DesignPatterns.sln`.

```sh
dotnet run --project DesignPatterns -- 2
dotnet test --filter "FullyQualifiedName~.Adapter.ExampleTests"
```

Bắt đầu ở `Example.Run()` trong [Example.cs](Example.cs). `IThermometer` là giao diện mà màn hình cần. `SensorAdapter` nhận một `OldSensor`, đọc độ F rồi đổi sang độ C.

Xem [ExampleTests.cs](../../DesignPatterns.Tests/02-Adapter/ExampleTests.cs). Các cặp 32 °F → 0 °C và 77 °F → 25 °C giúp phát hiện sai công thức. Trường hợp 33 °F kiểm tra phép chia có làm mất phần thập phân hay không.

## 2. Tìm cùng ý tưởng trong .NET

Trong [InDotNet.cs](InDotNet.cs), `MemoryStream` cung cấp byte, còn `StreamReader` cho người gọi đọc chữ qua giao diện của lớp `TextReader`. Hãy tìm dòng chuyển từ luồng byte sang văn bản.

Đọc thêm trên Microsoft Learn về [`StreamReader`](https://learn.microsoft.com/en-us/dotnet/api/system.io.streamreader?view=net-10.0).

## 3. Bài tập nâng cao

Bổ sung `KelvinAdapter` để dùng cảm biến `KelvinSensor` qua cùng `IThermometer`. Độ C bằng độ K trừ 273,15. Từ chối giá trị Kelvin âm.

1. Đọc [ExerciseTests.cs](../../DesignPatterns.Tests/02-Adapter/ExerciseTests.cs) để biết kết quả cần đạt.
2. Viết lại `KelvinAdapter.ReadCelsius()`, giữ nguyên lớp cảm biến.
3. Chạy riêng test của bài tập. [Exercise.cs](Exercise.cs) chứa lời giải tham khảo.

```sh
dotnet test --filter "FullyQualifiedName~.Adapter.ExerciseTests"
```

**Tự kiểm tra** — Viết thêm test cho 0 K. Nhiệt độ này hợp lệ và bằng −273,15 °C.
