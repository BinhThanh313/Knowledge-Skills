# Học 10 Design Pattern bằng C#

**Bắt đầu với [bài 01 · Strategy](DesignPatterns/01-Strategy/README.md).** Một đơn hàng nặng 2 kg. Cùng một nơi thanh toán, giao thường hết 20.000 đ, giao nhanh hết 30.000 đ. Bạn sẽ thay đổi quy tắc tính phí mà vẫn giữ nguyên lớp thanh toán.

> Chưa vững OOP/C#? Đọc [Nền tảng OOP & C#](00-NenTang/README.md) trước.

![Hai cách tính phí giao hàng](DesignPatterns/01-Strategy/diagram.svg)

## Chạy bài đầu tiên

1. Cài [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0). Giải nén toàn bộ thư mục. Lần chạy test đầu tiên cần mạng để tải xUnit và các gói kiểm thử từ NuGet.
2. Mở thư mục chứa `DesignPatterns.sln` trong trình soạn thảo. Nếu dùng Visual Studio hỗ trợ .NET 10, mở trực tiếp solution và đặt `DesignPatterns` làm Startup Project. Chọn Run rồi nhập số bài. Để chạy test, mở Test Explorer.
3. Mở cửa sổ lệnh trong thư mục chứa `DesignPatterns.sln`. Chạy hai lệnh sau.

```sh
dotnet run --project DesignPatterns -- 1
dotnet test --filter "FullyQualifiedName~.Strategy."
```

Dòng đầu chạy **ví dụ thực tế** và **ví dụ .NET**. Dòng thứ hai kiểm tra ví dụ và bài tập của Strategy. Chạy `dotnet run --project DesignPatterns` để mở menu hoặc `dotnet test` để kiểm tra cả 10 bài.

## Chọn bài

| Bài | Hướng dẫn và hình | Tình huống | Unit test |
| --- | --- | --- | --- |
| 01 | [Strategy](DesignPatterns/01-Strategy/README.md) | Tính phí giao hàng | [Ví dụ](DesignPatterns.Tests/01-Strategy/ExampleTests.cs) · [Bài tập](DesignPatterns.Tests/01-Strategy/ExerciseTests.cs) |
| 02 | [Adapter](DesignPatterns/02-Adapter/README.md) | Đọc nhiệt độ từ cảm biến cũ | [Ví dụ](DesignPatterns.Tests/02-Adapter/ExampleTests.cs) · [Bài tập](DesignPatterns.Tests/02-Adapter/ExerciseTests.cs) |
| 03 | [Decorator](DesignPatterns/03-Decorator/README.md) | Thêm tùy chọn cho cà phê | [Ví dụ](DesignPatterns.Tests/03-Decorator/ExampleTests.cs) · [Bài tập](DesignPatterns.Tests/03-Decorator/ExerciseTests.cs) |
| 04 | [Builder](DesignPatterns/04-Builder/README.md) | Soạn một đề kiểm tra | [Ví dụ](DesignPatterns.Tests/04-Builder/ExampleTests.cs) · [Bài tập](DesignPatterns.Tests/04-Builder/ExerciseTests.cs) |
| 05 | [Factory Method](DesignPatterns/05-FactoryMethod/README.md) | Chọn kênh gửi thông báo | [Ví dụ](DesignPatterns.Tests/05-FactoryMethod/ExampleTests.cs) · [Bài tập](DesignPatterns.Tests/05-FactoryMethod/ExerciseTests.cs) |
| 06 | [Observer](DesignPatterns/06-Observer/README.md) | Báo khi có bài học mới | [Ví dụ](DesignPatterns.Tests/06-Observer/ExampleTests.cs) · [Bài tập](DesignPatterns.Tests/06-Observer/ExerciseTests.cs) |
| 07 | [Command](DesignPatterns/07-Command/README.md) | Đổi tên và hoàn tác | [Ví dụ](DesignPatterns.Tests/07-Command/ExampleTests.cs) · [Bài tập](DesignPatterns.Tests/07-Command/ExerciseTests.cs) |
| 08 | [Composite](DesignPatterns/08-Composite/README.md) | Tính thời lượng khóa học | [Ví dụ](DesignPatterns.Tests/08-Composite/ExampleTests.cs) · [Bài tập](DesignPatterns.Tests/08-Composite/ExerciseTests.cs) |
| 09 | [Iterator](DesignPatterns/09-Iterator/README.md) | Lật thẻ ôn tập theo thứ tự | [Ví dụ](DesignPatterns.Tests/09-Iterator/ExampleTests.cs) · [Bài tập](DesignPatterns.Tests/09-Iterator/ExerciseTests.cs) |
| 10 | [Template Method](DesignPatterns/10-TemplateMethod/README.md) | Chấm bài theo quy trình chung | [Ví dụ](DesignPatterns.Tests/10-TemplateMethod/ExampleTests.cs) · [Bài tập](DesignPatterns.Tests/10-TemplateMethod/ExerciseTests.cs) |

## Đọc một bài theo thứ tự nào?

| Bước | Tệp cần mở | Việc cần làm |
| --- | --- | --- |
| 1 | `README.md` và `diagram.svg` | Đọc tình huống, nhìn sơ đồ, đoán kết quả trước khi chạy. |
| 2 | `Example.cs` và `ExampleTests.cs` | Bắt đầu từ `Example.Run()`. Theo lời gọi hàm đến chỗ quyết định kết quả. |
| 3 | `InDotNet.cs` | Đối chiếu với một API .NET. Các ví dụ chỉ ra điểm tương đồng về thiết kế. |
| 4 | `ExerciseTests.cs` | Đọc đầu vào và kết quả mong đợi. Tự viết lời giải trước khi xem mẫu. |
| 5 | `Exercise.cs` | Đối chiếu với lời giải, chạy lại test rồi tự thêm một trường hợp. |

**Cách đọc test.** `[Fact]` đánh dấu một ca kiểm thử. Với `[Theory]`, mỗi dòng `[InlineData(...)]` là một bộ dữ liệu. Đọc theo ba bước **Arrange** (chuẩn bị), **Act** (gọi hàm), **Assert** (kiểm tra). Trong `Assert.Equal(20_000, fee)`, số đầu là kết quả mong đợi và `fee` là giá trị thực tế.

**Thử một lần để hiểu test.** Mở [Example.cs của Strategy](DesignPatterns/01-Strategy/Example.cs), đổi giá giao thường từ `10_000` thành `9_000`. Chạy lại test Strategy. Bạn sẽ thấy đơn 2 kg còn 18.000 đ, trong khi test yêu cầu 20.000 đ. Hoàn tác thay đổi rồi chạy lại.

**Tự làm bài tập.** Bản mẫu đã có lời giải và các test đều chạy được. Muốn tự luyện từ đầu, hãy làm trên một bản sao. Đọc đề và test, giữ khai báo hàm rồi tạm thay phần thân hàm cần luyện bằng `throw new NotImplementedException();`. Chạy test để thấy phần còn thiếu, sau đó tự hoàn thành hàm.

## Cách tổ chức để dễ tìm

Solution là nơi mở chung hai project. Project `DesignPatterns` chứa các bài học và chương trình chạy thử. Project `DesignPatterns.Tests` tham chiếu đến `DesignPatterns` để kiểm tra hành vi. Code của bài học không cần biết về xUnit.

- Tìm bài bằng cùng tên thư mục ở cả hai project, chẳng hạn `01-Strategy`. Số chỉ thứ tự học. Trong code, tên namespace chỉ dùng tên pattern.
- `Program.cs` nhận số bài rồi gọi hai hàm `Run()`. Logic từng bài nằm trong thư mục của bài đó.
- Ví dụ ngắn có thể giữ các lớp liên quan trong một tệp để đọc liền mạch. Khi một lớp dài hoặc được dùng ở nhiều nơi, tách nó thành tệp riêng ngay trong bài đó.
- Muốn thêm bài 11, sao chép hai thư mục của một bài, đổi tên thư mục và namespace, viết lại ví dụ cùng test, bổ sung một lựa chọn trong `Program.cs` rồi cập nhật bảng mục lục.
