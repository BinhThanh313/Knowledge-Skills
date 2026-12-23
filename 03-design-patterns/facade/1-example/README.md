# Facade: ví dụ thực tế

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

![Nút Xem phim trên remote và OrderFacade gọi năm service](facade.svg)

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

Code chạy được: [`Orders.cs`](Orders.cs)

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

Test đầy đủ: [`OrderTests.cs`](OrderTests.cs). Chạy riêng phần này (từ thư mục `03-design-patterns`):

```bash
dotnet test --filter "FullyQualifiedName~Tests.Facade"
```
