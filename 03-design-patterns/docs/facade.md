# Facade

Nhóm: Structural. Ý định: cung cấp một interface đơn giản cho hệ thống con phức tạp gồm nhiều class.

## Vấn đề
Controller gọi thẳng 5 service (kho, giá, thanh toán, vận đơn, email), dễ phụ thuộc chặt và phải chép lại cùng chuỗi gọi ở mobile hoặc job nền. Ví dụ đời thực: nút "Xem phim" trên remote bật TV, HDMI, loa và tắt đèn.

```csharp
if (!_inventory.IsAvailable(cart.Items)) return BadRequest();
var price = _pricing.Calculate(cart.Items, cart.Coupon);
if (!_payment.Charge(cart.CustomerId, price).Success) return BadRequest();
_inventory.Reserve(cart.Items);
var ship = _shipping.CreateShipment(cart.Address);
_email.SendConfirmation(cart.CustomerId, ship.TrackingCode);
```

![Nút Xem phim trên remote và OrderFacade gọi năm service](images/facade.svg)

| Vai trò | Đời thực | Trong code |
| --- | --- | --- |
| Client | Người xem | `CheckoutController` |
| Facade | Nút "Xem phim" | `OrderFacade` |
| Hệ thống con | TV, HDMI, loa, đèn | `IInventoryService`, `IPricingService`... |

## Sơ đồ

```mermaid
classDiagram
    class OrderFacade {
        +PlaceOrder(Cart cart) OrderResult
    }
    CheckoutController --> OrderFacade
    OrderFacade --> InventoryService
    OrderFacade --> PricingService
    OrderFacade --> PaymentService
    OrderFacade --> ShippingService
    OrderFacade --> EmailService
```

## Code

```csharp
public sealed class OrderFacade(
    IInventoryService inventory,
    IPricingService pricing,
    IPaymentService payment,
    IShippingService shipping,
    IEmailService email)
{
    public OrderResult PlaceOrder(Cart cart)
    {
        if (!inventory.IsAvailable(cart.Items)) return OrderResult.Fail("Hết hàng");

        var total = pricing.Calculate(cart.Items, cart.Coupon);
        if (!payment.Charge(cart.CustomerId, total).Success) return OrderResult.Fail("Thanh toán lỗi");

        inventory.Reserve(cart.Items);
        var shipment = shipping.CreateShipment(cart.Address);
        email.SendConfirmation(cart.CustomerId, shipment.TrackingCode);
        return OrderResult.Ok(shipment.TrackingCode);
    }
}
```

Constructor có 5 tham số, nhiều hơn mức nên dùng cho hàm thường. Facade chấp nhận được vì việc của nó là gom hệ thống con; nếu số này còn tăng thì nên tách thành nhiều facade.

Code chạy được: [`Facade/Orders.cs`](../src/DesignPatterns/Facade/Orders.cs)

## Unit test

Dùng một fake đóng vai cả hệ thống con để ghi lại thứ tự gọi. Test chính là các nhánh dừng sớm: bước nào không được chạy.

```csharp
[Fact]
public void PlaceOrder_AllServicesSucceed_CallsThemInOrder()
{
    var shop = new FakeShop();

    var result = shop.CreateFacade().PlaceOrder(Cart);

    Assert.Equal(OrderResult.Ok("VN123"), result);
    Assert.Equal(
        ["IsAvailable", "Calculate", "Charge 7 10000", "Reserve", "CreateShipment Hà Nội", "SendConfirmation 7 VN123"],
        shop.Calls);
}

[Fact]
public void PlaceOrder_OutOfStock_DoesNotCharge()
{
    var shop = new FakeShop { InStock = false };
    Assert.False(shop.CreateFacade().PlaceOrder(Cart).Success);
    Assert.Equal(["IsAvailable"], shop.Calls);
}
```

Test đầy đủ: [`Facade/OrderTests.cs`](../src/DesignPatterns.Tests/Facade/OrderTests.cs). Chạy riêng phần này (từ thư mục `03-design-patterns`):

```bash
dotnet test src/DesignPatterns.sln --filter "FullyQualifiedName~Tests.Facade"
```

## Ưu / nhược

| Ưu | Nhược |
| --- | --- |
| Client gọn, ít phụ thuộc; che giấu độ phức tạp | Dễ thành God Object nếu ôm quá nhiều việc |
| Đổi bên trong không ảnh hưởng client; vẫn gọi lẻ được | Thêm một lớp trung gian |

Không dùng khi: chỉ bọc một class duy nhất mà không đơn giản hóa gì.
Dễ nhầm: Adapter làm khớp một interface có sẵn; Facade tạo interface mới đơn giản hơn cho nhiều class. Mediator điều phối giao tiếp hai chiều; Facade là cửa vào một chiều.

## Trong .NET
- `File.ReadAllText` / `WriteAllText` (che `FileStream`, `StreamReader`).
- `HttpClient` (socket, DNS, TLS, connection pool), `WebApplication.CreateBuilder`.
- `DbContext` (change tracking, sinh SQL, kết nối, transaction).

Ví dụ: `File.ReadAllText(path)` thay cho các bước sau.

```csharp
private static string ReadManually(string path)
{
    using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
    using var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
    return reader.ReadToEnd();
}
```

`JsonSerializer.Serialize` cũng là facade, che `Utf8JsonWriter` và bộ đệm byte.

Test cho các ví dụ: [`Facade/DotNetFacadeTests.cs`](../src/DesignPatterns.Tests/Facade/DotNetFacadeTests.cs)

## Bài tập nâng cao
Viết `EnrollmentFacade.Enroll(int studentId, int courseId)` phối hợp `IStudentService`, `ICourseService`, `IPaymentService`, `IEnrollmentRepository`, `INotificationService`:
- Thứ tự: kiểm tra học viên → khóa học → thanh toán → lưu → thông báo; bước nào lỗi thì dừng.
- Lưu lỗi sau khi đã thanh toán thì gọi `Refund`; gửi thông báo lỗi vẫn trả thành công và ghi log.
- Viết unit test (mock) cho từng nhánh lỗi và hoàn tiền.

<details>
<summary>Lời giải</summary>

- Code: [`Facade/Enrollments.cs`](../src/DesignPatterns/Facade/Enrollments.cs)
- Test: [`Facade/EnrollmentTests.cs`](../src/DesignPatterns.Tests/Facade/EnrollmentTests.cs)

```csharp
public EnrollmentResult Enroll(int studentId, int courseId)
{
    if (!students.Exists(studentId)) return EnrollmentResult.Fail("Học viên không tồn tại");
    if (!courses.TryGetFee(courseId, out var fee)) return EnrollmentResult.Fail("Khóa học không tồn tại");

    var payment = payments.Charge(studentId, fee);
    if (!payment.Success) return EnrollmentResult.Fail("Thanh toán lỗi");

    if (!TrySave(studentId, courseId))
    {
        payments.Refund(payment.TransactionId);
        return EnrollmentResult.Fail("Không lưu được, đã hoàn tiền");
    }

    NotifyIgnoringFailure(studentId, courseId);
    return EnrollmentResult.Ok();
}
```

Điểm cần chú ý:
- `Enroll` đọc như danh sách các bước; phần `try/catch` tách ra `TrySave` và `NotifyIgnoringFailure`.
- `catch (Exception)` ở đây là có chủ ý: khách đã trả tiền, nên lưu hỏng vì lý do gì cũng phải hoàn tiền. Lỗi luôn được ghi log.
- `Refund` cũng có thể lỗi. Lời giải để lỗi đó ném ra ngoài; dự án thật nên đưa vào hàng đợi để thử lại.
- Test dùng fake tự viết thay cho thư viện mock để không thêm dependency.

</details>
