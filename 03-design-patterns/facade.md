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
public class OrderFacade(IInventoryService inv, IPricingService price, IPaymentService pay, IShippingService ship, IEmailService mail) {
    public OrderResult PlaceOrder(Cart cart) {
        if (!inv.IsAvailable(cart.Items)) return OrderResult.Fail("Hết hàng");
        var total = price.Calculate(cart.Items, cart.Coupon);
        if (!pay.Charge(cart.CustomerId, total).Success) return OrderResult.Fail("Thanh toán lỗi");
        inv.Reserve(cart.Items);
        var s = ship.CreateShipment(cart.Address);
        mail.SendConfirmation(cart.CustomerId, s.TrackingCode);
        return OrderResult.Ok(s.TrackingCode);
    }
}
```

## Unit test

```csharp
[Fact]
public void PlaceOrder_OutOfStock_DoesNotCharge() {
    var inventory = new Mock<IInventoryService>(); var payment = new Mock<IPaymentService>();
    inventory.Setup(i => i.IsAvailable(It.IsAny<List<Item>>())).Returns(false);
    var facade = new OrderFacade(inventory.Object, Mock.Of<IPricingService>(), payment.Object, Mock.Of<IShippingService>(), Mock.Of<IEmailService>());
    Assert.False(facade.PlaceOrder(new Cart()).Success);
    payment.Verify(p => p.Charge(It.IsAny<int>(), It.IsAny<decimal>()), Times.Never);
}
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

## Bài tập
Viết `EnrollmentFacade.Enroll(int studentId, int courseId)` phối hợp `IStudentService`, `ICourseService`, `IPaymentService`, `IEnrollmentRepository`, `INotificationService`:
- Thứ tự: kiểm tra học viên → khóa học → thanh toán → lưu → thông báo; bước nào lỗi thì dừng.
- Lưu lỗi sau khi đã thanh toán thì gọi `Refund`; gửi thông báo lỗi vẫn trả thành công và ghi log.
- Viết unit test (mock) cho từng nhánh lỗi và hoàn tiền.
