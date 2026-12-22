# Facade

**Nhóm:** Structural · **Ý định:** Cung cấp **một interface đơn giản** cho một **hệ thống con phức tạp** gồm nhiều class.

[← Danh sách pattern](README.md)

---

## Output 1: Ví dụ thực tế, code mẫu, unit test

### Vấn đề

Đặt hàng cần phối hợp 5 service: kiểm tra kho, tính giá, thanh toán, tạo vận đơn, gửi email. Controller gọi trực tiếp từng cái:

```csharp
public IActionResult Checkout(CartDto cart)
{
    if (!_inventory.IsAvailable(cart.Items)) return BadRequest();
    var price = _pricing.Calculate(cart.Items, cart.Coupon);
    var payment = _payment.Charge(cart.CustomerId, price);
    if (!payment.Success) return BadRequest();
    _inventory.Reserve(cart.Items);
    var shipment = _shipping.CreateShipment(cart.Address);
    _email.SendConfirmation(cart.CustomerId, shipment.TrackingCode);
    return Ok();
}
```

Controller biết quá nhiều, phụ thuộc 5 service; app mobile hay job xử lý đơn lại phải chép y hệt chuỗi này.

### Ví dụ đời thực

**Nút "Xem phim" trên remote thông minh:** một nút bấm → bật TV, chuyển nguồn HDMI, bật loa, giảm đèn. Bạn không cần biết từng thiết bị hoạt động thế nào; muốn chỉnh riêng loa vẫn được.

### Sơ đồ

```mermaid
classDiagram
    class OrderFacade {
        +PlaceOrder(Cart cart) OrderResult
    }
    class InventoryService
    class PricingService
    class PaymentService
    class ShippingService
    class EmailService
    class CheckoutController
    CheckoutController --> OrderFacade
    OrderFacade --> InventoryService
    OrderFacade --> PricingService
    OrderFacade --> PaymentService
    OrderFacade --> ShippingService
    OrderFacade --> EmailService
```

### Code mẫu

```csharp
public class OrderFacade(
    IInventoryService inventory,
    IPricingService pricing,
    IPaymentService payment,
    IShippingService shipping,
    IEmailService email)
{
    public OrderResult PlaceOrder(Cart cart)
    {
        if (!inventory.IsAvailable(cart.Items))
            return OrderResult.Fail("Hết hàng");

        var price = pricing.Calculate(cart.Items, cart.Coupon);

        var charge = payment.Charge(cart.CustomerId, price);
        if (!charge.Success)
            return OrderResult.Fail("Thanh toán thất bại");

        inventory.Reserve(cart.Items);
        var shipment = shipping.CreateShipment(cart.Address);
        email.SendConfirmation(cart.CustomerId, shipment.TrackingCode);

        return OrderResult.Ok(shipment.TrackingCode);
    }
}

// Controller giờ rất gọn
public IActionResult Checkout(Cart cart, [FromServices] OrderFacade facade)
{
    var result = facade.PlaceOrder(cart);
    return result.Success ? Ok(result) : BadRequest(result.Error);
}
```

### Unit test

Facade điều phối nhiều service → dùng **mock** (vd. thư viện Moq hoặc NSubstitute) để kiểm tra **luồng gọi**:

```csharp
[Fact]
public void PlaceOrder_OutOfStock_DoesNotCharge()
{
    // Arrange
    var inventory = new Mock<IInventoryService>();
    inventory.Setup(i => i.IsAvailable(It.IsAny<List<Item>>())).Returns(false);
    var payment = new Mock<IPaymentService>();

    var facade = new OrderFacade(inventory.Object, Mock.Of<IPricingService>(),
        payment.Object, Mock.Of<IShippingService>(), Mock.Of<IEmailService>());

    // Act
    var result = facade.PlaceOrder(new Cart());

    // Assert
    Assert.False(result.Success);
    payment.Verify(p => p.Charge(It.IsAny<int>(), It.IsAny<decimal>()), Times.Never);
}

[Fact]
public void PlaceOrder_PaymentFails_DoesNotReserveStock()
{
    // Arrange: kho còn hàng, thanh toán thất bại
    // Assert: inventory.Verify(i => i.Reserve(...), Times.Never)
}
```

### Ưu / nhược

| Ưu | Nhược |
|----|-------|
| Client đơn giản, ít phụ thuộc | Facade có thể thành **God Object** nếu ôm quá nhiều |
| Che giấu độ phức tạp của hệ thống con | Thêm một lớp trung gian |
| Đổi bên trong hệ thống con không ảnh hưởng client | |
| Hệ thống con vẫn dùng trực tiếp được khi cần | |

**Phân biệt:**
- **Facade vs Adapter:** Adapter làm **một** interface khớp với interface **có sẵn**; Facade tạo interface **mới, đơn giản hơn** cho **nhiều** class.
- **Facade vs Mediator:** Facade chỉ là cửa vào một chiều; các service bên trong không biết Facade. Mediator thì các thành phần giao tiếp **qua** mediator.

**Ứng dụng kiến trúc:** Tầng **Application Service** trong N-tier / Clean Architecture thường đóng vai Facade; **public API của một module** trong Modular Monolith cũng là Facade.

---

## Output 2: Ví dụ trong .NET

| Nơi dùng | Che giấu điều gì |
|----------|------------------|
| `File.ReadAllText`, `File.WriteAllText` | Mở `FileStream`, tạo `StreamReader`, đọc, đóng |
| `HttpClient` | Kết nối socket, DNS, TLS, pool kết nối, chuỗi handler |
| `WebApplication.CreateBuilder(args)` | Cấu hình logging, configuration, DI, Kestrel mặc định |
| `DbContext` (EF Core) | Change tracking, sinh SQL, quản lý kết nối, transaction |

**`File.ReadAllText`**

```csharp
// Facade: một dòng
string text = File.ReadAllText("data.txt");

// Những gì nó che giấu
using (var stream = new FileStream("data.txt", FileMode.Open, FileAccess.Read))
using (var reader = new StreamReader(stream))
{
    string text2 = reader.ReadToEnd();
}
```

**`DbContext`**

```csharp
db.Orders.Add(new Order { CustomerId = 1 });
await db.SaveChangesAsync();   // mở kết nối, sinh INSERT, chạy transaction, cập nhật Id
```

---

## Output 3: Bài tập nâng cao

**Đề:** **Facade đăng ký khóa học** cho hệ thống e-learning.

Các service con: `IStudentService` (kiểm tra học viên tồn tại, bị khóa?), `ICourseService` (còn chỗ? đã đăng ký?), `IPaymentService`, `IEnrollmentRepository`, `INotificationService`.

**Yêu cầu:**
- [ ] `EnrollmentFacade.Enroll(int studentId, int courseId)` trả về `EnrollmentResult` (thành công / mã lỗi cụ thể).
- [ ] Thứ tự: kiểm tra học viên → kiểm tra khóa học → thanh toán → lưu → thông báo.
- [ ] Bước nào lỗi thì **dừng**, không gọi các bước sau.
- [ ] Lưu đăng ký thất bại sau khi đã thanh toán → gọi `IPaymentService.Refund`.
- [ ] Gửi thông báo lỗi **không** làm hỏng việc đăng ký (vẫn trả về thành công, ghi log).
- [ ] Unit test (dùng mock) cho từng nhánh: học viên bị khóa, hết chỗ, đã đăng ký, thanh toán lỗi, lưu lỗi → hoàn tiền, thông báo lỗi.

**Câu hỏi:** Facade này có vi phạm SRP không? Khi nào nên tách thành nhiều facade nhỏ?
