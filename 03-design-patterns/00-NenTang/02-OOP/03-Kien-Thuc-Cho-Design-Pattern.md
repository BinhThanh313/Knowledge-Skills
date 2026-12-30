[← Mục lục Nền tảng](../README.md)

# 2.3 · Kiến thức đặc biệt quan trọng với Design Pattern

| Kiến thức | Hiểu đơn giản |
| --- | --- |
| Interface | Quy định đối tượng phải làm được gì |
| Abstract Class | Lớp nền có thể cung cấp cả hành vi chung và hành vi cần lớp con hoàn thiện |
| Override | Lớp con viết lại cách thực hiện phương thức của lớp cha |
| Overload | Nhiều phương thức cùng tên nhưng khác danh sách tham số |
| Composition | Tạo đối tượng bằng cách kết hợp các đối tượng thành phần |
| Dependency Injection | Truyền đối tượng cần sử dụng từ bên ngoài vào |

## 1. Interface, Abstract Class & Override

Dùng `interface` khi chỉ cần **bản hợp đồng** chung hành vi (không chia sẻ code). Dùng `abstract class` khi vừa có **quy trình chung** vừa có bước trống để lớp con `override`. Lấy ngay ví dụ `IPet` / `PetHouse` bạn đã tự viết:

```csharp
// Interface: chỉ quy định thú cưng phải biết Speak(name)
public interface IPet
{
    string Speak(string name);
}

public class Dog : IPet
{
    public string Speak(string name) => $"Dog: {name}";
}

// Abstract Class: có sẵn quy trình Call, chừa trống CreatePet cho lớp con
public abstract class PetHouse
{
    protected abstract IPet CreatePet();

    public string Call(string name) => CreatePet().Speak(name);
}

// Override: lớp con điền đúng phần CreatePet bị để trống
public class DogHouse : PetHouse
{
    protected override IPet CreatePet() => new Dog();
}
```

> Khác với **Override** (lớp con ghi đè hàm `abstract`/`virtual` của lớp cha), **Overload** là nhiều hàm **cùng tên trong cùng một class** nhưng khác số lượng hoặc kiểu tham số.

### Bảng so sánh `interface` / `abstract class` / `virtual` / `override`

| Từ khóa | Có thân hàm? | `new` trực tiếp được? | Lớp con có bắt buộc viết lại? | Khi nào dùng? |
| --- | --- | --- | --- | --- |
| `interface` | Không (chỉ khai báo "hợp đồng") | Không | Bắt buộc cài đặt mọi hàm | Chỉ cần cam kết chung hành vi, không có code dùng chung |
| `abstract class` | Có thể có cả hàm có thân và hàm trống (`abstract`) | Không | Bắt buộc `override` hàm `abstract` | Vừa có **quy trình chung** vừa có **bước để lớp con điền** |
| `virtual` (trong class) | Có thân mặc định | Được (nếu class không `abstract`) | Không bắt buộc, muốn đổi thì `override` | Có cách làm mặc định sẵn, chỉ vài lớp con cần sửa |
| `override` | Có | — | — | Dùng ở lớp con để viết lại hàm `abstract` hoặc `virtual` của lớp cha |

- Hai lớp **không cần chia sẻ code**, chỉ cần làm được cùng một việc (`NormalDelivery` và `FastDelivery`, `Dog` và `Cat`) → dùng **`interface`**.
- Nhiều lớp **dùng chung một quy trình**, chỉ khác 1–2 bước con (`SchoolNotice`, `AnswerChecker`) → dùng **`abstract class`**.
- Bước con **đã có cách làm mặc định hợp lý**, lớp con nào thích thì sửa → đánh dấu **`virtual`** ở lớp cha, lớp con dùng **`override`**.

### Ví dụ nhanh về `virtual`

```csharp
public abstract class Greeting
{
    public string Hello(string name) => $"{Prefix()} {name}";

    // Có sẵn mặc định "Xin chào", lớp con muốn đổi thì override
    protected virtual string Prefix() => "Xin chào";
}

public class FormalGreeting : Greeting
{
    protected override string Prefix() => "Kính chào";
}
```

## 2. Overload (Nạp chồng phương thức)

```csharp
public class Printer
{
    public string Print(string text) => text;
    public string Print(string text, int copies) => string.Join(" | ", Enumerable.Repeat(text, copies));
}
```

## 3. Composition (Kết hợp thành phần)

Thay vì kế thừa cứng nhắc, bạn tạo class mới bằng cách **giữ một đối tượng khác bên trong** ("has-a") rồi nhờ nó làm hộ. Rất hợp khi cần ghép nối linh hoạt (Strategy, Adapter, Decorator, Composite).

- **Composition ("has-a" / chứa):** truyền một `interface` vào constructor hoặc tham số hàm rồi nhờ nó làm hộ.
  - Ví dụ: `WithIceCream` **chứa** `private readonly IDrink drink;`.
  - Ưu điểm: ghép nối linh hoạt lúc chạy (có thể bọc nhiều lớp tùy ý).
- **Inheritance ("is-a" / là):** lớp con kế thừa `abstract class` và `override` một bước con.
  - Ví dụ: `EmailNotice` **là** một `SchoolNotice`.
  - Ưu điểm: khóa chặt quy trình chung ở lớp cha, lớp con không phá vỡ thứ tự bước.

```csharp
public class WithIceCream : IDrink
{
    private readonly IDrink drink; // chứa một IDrink bên trong

    public WithIceCream(IDrink drink)
    {
        this.drink = drink;
    }

    public int Price() => drink.Price() + 8_000;
}
```

## 4. Dependency Injection (Truyền phụ thuộc từ bên ngoài)

**Trước (khó thay đổi, khó test)** — class tự `new` phụ thuộc cứng bên trong:

```csharp
public class BadOrder
{
    public int GetDeliveryPrice(int kg)
    {
        var delivery = new NormalDelivery(); // bị khóa cứng vào giao thường!
        return delivery.GetPrice(kg);
    }
}
```

**Sau (Dependency Injection)** — truyền `IDelivery` từ bên ngoài vào qua **tham số hàm** (hoặc qua **constructor** như `WithIceCream(IDrink drink)`):

```csharp
public class Order
{
    public int GetDeliveryPrice(int kg, IDelivery delivery)
    {
        return delivery.GetPrice(kg);
    }
}
```

Nhờ DI, lúc chạy thật bạn truyền `NormalDelivery` hay `FastDelivery` tùy ý, còn lúc viết unit test bạn truyền object giả để test dễ dàng.

## Khái niệm OOP ↔ 10 Design Pattern

| Hướng chính | Pattern trong repo |
| --- | --- |
| **Composition + Đa hình** | **01 · Strategy**, **02 · Adapter**, **03 · Decorator**, **08 · Composite** |
| **Inheritance + Đa hình** | **05 · Factory Method**, **10 · Template Method** |
| **Đóng gói + trừu tượng hành vi/dữ liệu** | **04 · Builder**, **06 · Observer**, **07 · Command**, **09 · Iterator** |

## Liên hệ Design Pattern

- [05-FactoryMethod/Example.cs](../../DesignPatterns/05-FactoryMethod/Example.cs) — `IMessageSender` (`interface`), `SchoolNotice` (`abstract class`), `EmailNotice` (`override`).
- [05-FactoryMethod/Exercise.cs](../../DesignPatterns/05-FactoryMethod/Exercise.cs) — bài `IPet` / `Dog` / `Cat` / `PetHouse` của chính bạn.
- [05-FactoryMethod/InDotNet.cs](../../DesignPatterns/05-FactoryMethod/InDotNet.cs) — `XmlDocument.CreateElement` có nhiều **overload** (1 tham số gọi sang bản 3 tham số mà `SchoolDocument` đã `override`).
- [10-TemplateMethod/Example.cs](../../DesignPatterns/10-TemplateMethod/Example.cs) — `AnswerChecker` giữ quy trình chung `GetScore`, lớp con `override IsCorrect`.
- [03-Decorator/Exercise.cs](../../DesignPatterns/03-Decorator/Exercise.cs) — **Composition + Constructor Injection** (`WithIceCream` nhận `IDrink` qua constructor).
- [01-Strategy/Example.cs](../../DesignPatterns/01-Strategy/Example.cs) — **Method Injection** (`GetDeliveryPrice(int kg, IDelivery delivery)`).

## Bài tập mini

Sửa class `Notifier` sau để áp dụng **Dependency Injection qua constructor** (thay vì tự `new EmailSender()` bên trong):

```csharp
public class Notifier
{
    public string Notify(string message) => new EmailSender().Send(message);
}
```

<details>
<summary>Đáp án</summary>

```csharp
public class Notifier
{
    private readonly IMessageSender _sender;

    public Notifier(IMessageSender sender)
    {
        _sender = sender;
    }

    public string Notify(string message) => _sender.Send(message);
}
```

</details>
