# Ôn thi 10 Design Pattern

Bản dễ hiểu của [README](README.md): dịch từ trước, code ngắn để viết ra giấy, rồi đọc thành lời.

## Câu trả lời khi được hỏi

**Design Pattern là gì?**

> Design Pattern là giải pháp thiết kế có thể dùng lại cho những vấn đề thường gặp khi làm phần mềm. Nó giúp code linh hoạt, dễ bảo trì và dễ mở rộng.

**Có mấy nhóm?** Ba nhóm, nhớ theo số **3 - 3 - 4**:

| Nhóm | Nghĩa | Gồm |
| --- | --- | --- |
| Creational | Khởi tạo: tạo đối tượng thế nào | Factory Method, Builder, Singleton |
| Structural | Cấu trúc: ghép các class thế nào | Adapter, Decorator, Facade |
| Behavioral | Hành vi: các đối tượng làm việc với nhau thế nào | Strategy, Observer, Chain of Responsibility, Template Method |

## Từ phải nhớ

**Từ của C#.** Khi thi phải viết đúng, không đổi được:

| Trong code | Nghĩa |
| --- | --- |
| `interface` | bản yêu cầu: chỉ ghi phải làm được gì |
| `class A : B` | A làm theo B, hoặc A là con của B |
| `abstract` | để trống, class con phải viết |
| `override` | class con viết phần để trống đó |
| `new` | tạo đối tượng |
| `return this` | trả về chính nó |
| `=>` | viết tắt của `{ return ...; }` |
| `public` | bên ngoài dùng được |
| `private` | chỉ dùng bên trong class |
| `protected` | class cha và class con dùng được |
| `static` | dùng chung, không cần `new` |
| `sealed` | không cho class khác kế thừa |
| `event` | sự kiện, cho người khác đăng ký nghe |
| `Action` | một hàm được cất trong biến |
| `bool` | đúng (`true`) hoặc sai (`false`) |

**Từ trong phần lý thuyết:**

| Từ | Nghĩa |
| --- | --- |
| `object, instance` | đối tượng cụ thể, tạo ra bằng `new` |
| `constructor` | hàm tạo, chạy lúc `new` |
| `implement` | làm theo một interface |
| `implementation` | class làm theo interface đó |
| `subsystem` | các bộ phận nhỏ bên trong |
| `composition` | chứa một đối tượng khác bên trong mình |
| `inheritance` | kế thừa, quan hệ cha con |

**Từ trong bài kiểm tra (unit test):**

| Trong code | Nghĩa |
| --- | --- |
| `Assert.Equal(a, b)` | a phải bằng b |
| `Assert.True(x)` | x phải đúng |
| `Assert.Same(a, b)` | a và b là cùng một đối tượng |
| `Assert.IsType<A>(x)` | x phải thuộc loại A |

> Các tên còn lại như `Product`, `Milk`, `Handler` là do người viết tự đặt. Đổi sang tiếng Việt thì code vẫn đúng. Riêng tên 10 pattern phải nhớ bằng tiếng Anh.

## 1. Factory Method

**Nhóm khởi tạo.** Nghĩa: hàm nhà máy. Giao việc tạo đối tượng cho class con.

**Đời thường:** bạn gọi món, đầu bếp phụ trách món nào thì làm món đó.

| Trong code | Nghĩa |
| --- | --- |
| `IProduct` | bản yêu cầu cho sản phẩm |
| `ProductA` | sản phẩm loại A |
| `Factory` | nhà máy |
| `FactoryA` | nhà máy làm ra loại A |
| `Create` | tạo |

```csharp
interface IProduct { }

class ProductA : IProduct { }

abstract class Factory
{
    public abstract IProduct Create();
}

class FactoryA : Factory
{
    public override IProduct Create()
        => new ProductA();
}
```

**Đọc thành lời:**

1. Có một loại hàng chung là sản phẩm. Loại A là một sản phẩm.
2. Nhà máy cha nói: "phải có hàm tạo", nhưng để trống.
3. Nhà máy A điền vào: tạo ra sản phẩm A.

**Bài kiểm tra (unit test):**

```csharp
Assert.IsType<ProductA>(new FactoryA().Create());
```

Đọc là: nhà máy A tạo ra thì phải là sản phẩm A.

**Công thức nhớ:** `abstract` + `override Create()`

**Trong .NET:** `DbProviderFactory.CreateConnection()`, tạo kết nối tới cơ sở dữ liệu.

**Bài tập:** Thêm sản phẩm B và nhà máy B. Kiểm tra nhà máy B tạo đúng loại B.

<details><summary>Xem lời giải</summary>

```csharp
class ProductB : IProduct { }

class FactoryB : Factory
{
    public override IProduct Create()
        => new ProductB();
}

// Kiểm tra
Assert.IsType<ProductB>(new FactoryB().Create());
```

</details>

## 2. Builder

**Nhóm khởi tạo.** Nghĩa: người xây dựng. Tạo đối tượng từng bước.

**Đời thường:** mua bánh mì, chọn từng loại nhân, chọn xong người bán mới làm.

| Trong code | Nghĩa |
| --- | --- |
| `Pizza` | bánh pizza |
| `PizzaBuilder` | thợ làm pizza |
| `Cheese` | phô mai |
| `AddCheese` | thêm phô mai |
| `Build` | hoàn thành, tạo ra bánh |

```csharp
class Pizza
{
    public bool Cheese;
}

class PizzaBuilder
{
    private bool cheese;

    public PizzaBuilder AddCheese()
    {
        cheese = true;
        return this;
    }

    public Pizza Build()
        => new Pizza { Cheese = cheese };
}
```

**Đọc thành lời:**

1. Bánh pizza có thể có phô mai hoặc không.
2. Thợ nghe "thêm phô mai" thì ghi nhớ lại, rồi trả về chính mình để nghe yêu cầu tiếp.
3. Nghe "hoàn thành" thì mới làm ra cái bánh đúng như đã ghi.

**Bài kiểm tra (unit test):**

```csharp
var pizza = new PizzaBuilder().AddCheese().Build();
Assert.True(pizza.Cheese);
```

Đọc là: đã gọi thêm phô mai thì bánh phải có phô mai.

**Công thức nhớ:** `return this` + `Build()`

**Trong .NET:** `StringBuilder` ghép chữ từng phần, `WebApplicationBuilder` dựng ứng dụng web.

**Bài tập:** Thêm hàm `AddMeat()` (thêm thịt). Kiểm tra bánh có cả thịt và phô mai.

<details><summary>Xem lời giải</summary>

```csharp
class Pizza
{
    public bool Cheese;
    public bool Meat;
}

class PizzaBuilder
{
    private bool cheese;
    private bool meat;

    public PizzaBuilder AddCheese()
    {
        cheese = true;
        return this;
    }

    public PizzaBuilder AddMeat()
    {
        meat = true;
        return this;
    }

    public Pizza Build()
        => new Pizza { Cheese = cheese, Meat = meat };
}

// Kiểm tra
var pizza = new PizzaBuilder().AddCheese().AddMeat().Build();
Assert.True(pizza.Cheese);
Assert.True(pizza.Meat);
```

</details>

## 3. Singleton

**Nhóm khởi tạo.** Nghĩa: đơn chiếc. Cả chương trình chỉ có một đối tượng.

**Đời thường:** một nước chỉ có một chính phủ. Trong ứng dụng, mọi nơi dùng chung một bản cấu hình.

| Trong code | Nghĩa |
| --- | --- |
| `Singleton` | class chỉ có một đối tượng |
| `Instance` | đối tượng duy nhất đó |

```csharp
sealed class Singleton
{
    private Singleton() { }

    public static Singleton Instance { get; }
        = new Singleton();
}
```

**Đọc thành lời:**

1. Hàm tạo là `private`, nên bên ngoài không `new` được.
2. Class tự tạo sẵn một cái và cất vào `Instance`.
3. Ai cần thì lấy `Singleton.Instance`. `{ get; }` nghĩa là chỉ lấy ra, không thay được.

**Bài kiểm tra (unit test):**

```csharp
Assert.Same(Singleton.Instance, Singleton.Instance);
```

Đọc là: lấy hai lần phải ra cùng một cái.

**Công thức nhớ:** `private` hàm tạo + `static Instance`

**Trong .NET:** `AddSingleton<T>()`, nhờ .NET giữ một cái dùng chung.

**Bài tập:** Lấy đối tượng ở hai nơi khác nhau. Kiểm tra đó là cùng một cái.

<details><summary>Xem lời giải</summary>

```csharp
var first = Singleton.Instance;
var second = Singleton.Instance;

Assert.Same(first, second);
```

</details>

## 4. Adapter

**Nhóm cấu trúc.** Nghĩa: bộ chuyển đổi. Đổi cách gọi cũ thành cách gọi ta cần.

**Đời thường:** cục chuyển ổ cắm điện.

| Trong code | Nghĩa |
| --- | --- |
| `ITarget` | cách gọi mà ta cần |
| `Request` | yêu cầu, gọi |
| `OldClass` | class cũ |
| `OldRequest` | cách gọi cũ |
| `Adapter` | bộ chuyển đổi |

```csharp
interface ITarget
{
    string Request();
}

class OldClass
{
    public string OldRequest() => "OK";
}

class Adapter : ITarget
{
    private OldClass old = new OldClass();

    public string Request()
        => old.OldRequest();
}
```

**Đọc thành lời:**

1. Ta cần hàm tên `Request`.
2. Class cũ làm được việc, nhưng hàm lại tên `OldRequest`.
3. Bộ chuyển có hàm `Request` như ta cần, bên trong gọi sang `OldRequest`.

**Bài kiểm tra (unit test):**

```csharp
Assert.Equal("OK", new Adapter().Request());
```

Đọc là: gọi theo cách mới vẫn nhận được kết quả của class cũ.

**Công thức nhớ:** Interface mới + đối tượng cũ bên trong

**Trong .NET:** `StreamReader`, chuyển dữ liệu byte thành chữ.

**Bài tập:** Có thêm một máy in cũ `OldPrinter`. Viết bộ chuyển để gọi được bằng `Request()`.

<details><summary>Xem lời giải</summary>

```csharp
class OldPrinter
{
    public string Print() => "Print";
}

class PrinterAdapter : ITarget
{
    private OldPrinter printer = new OldPrinter();

    public string Request()
        => printer.Print();
}

// Kiểm tra
Assert.Equal("Print", new PrinterAdapter().Request());
```

</details>

## 5. Decorator

**Nhóm cấu trúc.** Nghĩa: người trang trí. Bọc thêm bên ngoài để thêm việc.

**Đời thường:** cà phê thêm sữa, thêm đường. Vẫn là cà phê, chỉ thêm vị và thêm tiền.

| Trong code | Nghĩa |
| --- | --- |
| `ICoffee` | bản yêu cầu: đồ uống phải có giá |
| `Coffee` | cà phê |
| `Milk` | lớp bọc thêm sữa |
| `Cost` | giá |

```csharp
interface ICoffee
{
    int Cost();
}

class Coffee : ICoffee
{
    public int Cost() => 10;
}

class Milk : ICoffee
{
    private ICoffee coffee;

    public Milk(ICoffee c) { coffee = c; }

    public int Cost() => coffee.Cost() + 5;
}
```

**Đọc thành lời:**

1. Cà phê giá 10.
2. Ly thêm sữa **cũng là** cà phê, và **chứa** một ly cà phê bên trong.
3. Giá của nó = giá ly bên trong + 5.

**Bài kiểm tra (unit test):**

```csharp
Assert.Equal(15, new Milk(new Coffee()).Cost());
```

Đọc là: cà phê 10 thêm sữa 5 thì phải bằng 15. Đọc `new Milk(new Coffee())` từ trong ra ngoài.

**Công thức nhớ:** Cùng interface + bọc đối tượng bên trong

**Trong .NET:** `GZipStream` bọc thêm việc nén, `BufferedStream` bọc thêm việc gom dữ liệu.

**Bài tập:** Thêm lớp đường `Sugar` giá 2. Cà phê sữa đường phải có giá 17.

<details><summary>Xem lời giải</summary>

```csharp
class Sugar : ICoffee
{
    private ICoffee coffee;

    public Sugar(ICoffee c) { coffee = c; }

    public int Cost() => coffee.Cost() + 2;
}

// Kiểm tra: 10 + 5 + 2 = 17
Assert.Equal(17, new Sugar(new Milk(new Coffee())).Cost());
```

</details>

## 6. Facade

**Nhóm cấu trúc.** Nghĩa: mặt tiền. Một hàm đơn giản, bên trong lo nhiều việc.

**Đời thường:** bấm một nút, cả tivi và loa cùng bật.

| Trong code | Nghĩa |
| --- | --- |
| `TV` | tivi |
| `Speaker` | loa |
| `On` | bật |
| `Facade` | bộ điều khiển chung |
| `Watch` | xem phim |

```csharp
class TV
{
    public string On() => "TV";
}

class Speaker
{
    public string On() => "Speaker";
}

class Facade
{
    private TV tv = new TV();
    private Speaker speaker = new Speaker();

    public string Watch()
        => tv.On() + speaker.On();
}
```

**Đọc thành lời:**

1. Tivi và loa, mỗi cái tự biết cách bật.
2. Bộ điều khiển chứa cả hai.
3. Gọi "xem phim" một lần, nó bật lần lượt từng cái.

**Bài kiểm tra (unit test):**

```csharp
Assert.Equal("TVSpeaker", new Facade().Watch());
```

Đọc là: gọi một hàm, cả hai cái đều phải được bật. Hai chữ dính liền vì dấu `+` nối chúng lại.

**Công thức nhớ:** Nhiều đối tượng + một hàm điều khiển

**Trong .NET:** `File.ReadAllText()`, một dòng lo hết việc mở, đọc và đóng file.

**Bài tập:** Thêm máy chiếu `Projector`. Một lệnh phải bật cả ba.

<details><summary>Xem lời giải</summary>

```csharp
class Projector
{
    public string On() => "Projector";
}

class Facade
{
    private TV tv = new TV();
    private Speaker speaker = new Speaker();
    private Projector projector = new Projector();

    public string Watch()
        => tv.On() + speaker.On() + projector.On();
}

// Kiểm tra
Assert.Equal("TVSpeakerProjector", new Facade().Watch());
```

</details>

## 7. Strategy

**Nhóm hành vi.** Nghĩa: chiến lược, cách làm. Có nhiều cách, chọn một cách để dùng, đổi được lúc đang chạy.

**Đời thường:** bản đồ cho chọn đi ô tô hay xe máy.

| Trong code | Nghĩa |
| --- | --- |
| `IStrategy` | bản yêu cầu cho mọi cách đi |
| `Execute` | thực hiện |
| `Car` | ô tô |
| `Bike` | xe máy |
| `Context` | nơi sử dụng, ở đây là bản đồ |
| `Run` | chạy |

```csharp
interface IStrategy
{
    string Execute();
}

class Car : IStrategy
{
    public string Execute() => "Car";
}

class Bike : IStrategy
{
    public string Execute() => "Bike";
}

class Context
{
    public IStrategy Strategy;

    public string Run() => Strategy.Execute();
}
```

**Đọc thành lời:**

1. Cách đi nào cũng phải thực hiện được.
2. Ô tô và xe máy, mỗi cái làm theo kiểu của mình.
3. Bản đồ giữ một cách đi. Khi chạy, nó gọi cách đang được chọn.

**Bài kiểm tra (unit test):**

```csharp
var ctx = new Context { Strategy = new Car() };
Assert.Equal("Car", ctx.Run());

ctx.Strategy = new Bike();
Assert.Equal("Bike", ctx.Run());
```

Đọc là: chọn ô tô thì ra ô tô, đổi sang xe máy thì ra xe máy.

**Công thức nhớ:** Interface + `Context` (nơi sử dụng)

**Trong .NET:** `IComparer<T>`, đưa cách so sánh vào hàm sắp xếp.

**Bài tập:** Thêm cách đi xe buýt `Bus`. Kiểm tra đổi sang được.

<details><summary>Xem lời giải</summary>

```csharp
class Bus : IStrategy
{
    public string Execute() => "Bus";
}

// Kiểm tra
var ctx = new Context { Strategy = new Car() };
ctx.Strategy = new Bus();
Assert.Equal("Bus", ctx.Run());
```

</details>

## 8. Observer

**Nhóm hành vi.** Nghĩa: người quan sát. Có chuyện mới thì tự báo cho mọi người đã đăng ký.

**Đời thường:** đăng ký kênh YouTube, có video mới là được báo.

| Trong code | Nghĩa |
| --- | --- |
| `Subject` | nơi phát tin |
| `Changed` | có thay đổi, có tin mới |
| `Notify` | báo tin |
| `Invoke` | gọi tất cả hàm đã đăng ký |
| `notified` | đã nhận được tin |
| `+=` | đăng ký nghe |
| `-=` | hủy đăng ký |

```csharp
class Subject
{
    public event Action Changed = delegate { };

    public void Notify()
    {
        Changed.Invoke();
    }
}
```

**Đọc thành lời:**

1. Kênh có một chỗ để đăng ký, tên là `Changed`.
2. `= delegate { }` là đặt sẵn một hàm rỗng, để chưa ai đăng ký thì báo tin cũng không bị lỗi.
3. Gọi `Notify` thì mọi người đã đăng ký đều được báo.

**Bài kiểm tra (unit test):**

```csharp
var subject = new Subject();
bool notified = false;

subject.Changed += () => notified = true;
subject.Notify();

Assert.True(notified);
```

Đọc là: lúc đầu chưa nhận tin. Đăng ký "có tin thì đánh dấu đã nhận". Kênh báo tin, thì phải được đánh dấu.

**Công thức nhớ:** Đăng ký `+=` + báo tin `Notify()`

**Trong .NET:** `event`, `IObservable<T>`.

**Bài tập:** Đăng ký rồi hủy đăng ký. Người đã hủy không được nhận tin nữa.

<details><summary>Xem lời giải</summary>

```csharp
var subject = new Subject();
int count = 0;
Action listener = () => count++;

subject.Changed += listener;
subject.Notify();              // nhận được, count = 1

subject.Changed -= listener;
subject.Notify();              // đã hủy, count vẫn là 1

Assert.Equal(1, count);
```

Phải cất hàm vào biến `listener` để lúc hủy còn biết là hủy cái nào.

</details>

## 9. Chain of Responsibility

**Nhóm hành vi.** Nghĩa: chuỗi trách nhiệm. Xử lý được thì xử lý, không được thì chuyển người kế tiếp.

**Đời thường:** nhân viên không giải quyết được thì chuyển lên quản lý.

| Trong code | Nghĩa |
| --- | --- |
| `Handler` | người xử lý |
| `Next` | người kế tiếp |
| `Handle` | xử lý |
| `Staff` | nhân viên |
| `Manager` | quản lý |
| `Reject` | từ chối |
| `Handler?` | có thể có người, có thể không có ai |

```csharp
abstract class Handler
{
    public Handler? Next;
    public abstract string Handle(int n);
}

class Staff : Handler
{
    public override string Handle(int n)
        => n <= 100 ? "Staff"
            : Next?.Handle(n) ?? "Reject";
}

class Manager : Handler
{
    public override string Handle(int n)
        => "Manager";
}
```

**Đọc thành lời:**

1. Người xử lý nào cũng biết người kế tiếp là ai, và phải có hàm xử lý.
2. Nhân viên: số từ 100 trở xuống thì tự làm.
3. Lớn hơn 100 thì chuyển người kế tiếp. Không có ai kế tiếp thì từ chối.
4. Quản lý: việc nào cũng nhận.

Dòng khó nhất, tách ra từng phần:

| Trong code | Nghĩa |
| --- | --- |
| `n <= 100 ? "Staff" : ...` | nếu n từ 100 trở xuống thì trả "Staff", không thì làm phần sau dấu `:` |
| `Next?.Handle(n)` | có người kế tiếp thì nhờ họ xử lý |
| `?? "Reject"` | không có ai thì trả "Reject" |

**Bài kiểm tra (unit test):**

```csharp
var staff = new Staff { Next = new Manager() };

Assert.Equal("Staff", staff.Handle(50));
Assert.Equal("Manager", staff.Handle(200));
```

Đọc là: số 50 thì nhân viên làm. Số 200 quá sức nên quản lý làm.

**Công thức nhớ:** `Next` + `Handle()`

**Trong .NET:** Middleware của ASP.NET Core, yêu cầu đi qua từng trạm.

**Bài tập:** Thêm cấp giám đốc `Director`. Quản lý chỉ làm tới 1000, hơn nữa thì chuyển giám đốc.

<details><summary>Xem lời giải</summary>

```csharp
class Manager : Handler
{
    public override string Handle(int n)
        => n <= 1000 ? "Manager"
            : Next?.Handle(n) ?? "Reject";
}

class Director : Handler
{
    public override string Handle(int n)
        => "Director";
}

// Kiểm tra
var manager = new Manager { Next = new Director() };
var staff = new Staff { Next = manager };

Assert.Equal("Director", staff.Handle(5000));
```

Phải sửa cả quản lý, vì trước đó quản lý nhận hết mọi việc nên không bao giờ chuyển tiếp.

</details>

## 10. Template Method

**Nhóm hành vi.** Nghĩa: khuôn mẫu. Class cha giữ thứ tự các bước, class con điền nội dung.

**Đời thường:** pha trà hay cà phê đều phải đun nước trước, chỉ khác bước pha.

| Trong code | Nghĩa |
| --- | --- |
| `Drink` | đồ uống |
| `Make` | làm |
| `Boil` | đun nước |
| `Brew` | pha |
| `Tea` | trà |
| `Coffee` | cà phê |

```csharp
abstract class Drink
{
    public string Make()
        => "Boil -> " + Brew();

    protected abstract string Brew();
}

class Tea : Drink
{
    protected override string Brew()
        => "Tea";
}

class Coffee : Drink
{
    protected override string Brew()
        => "Coffee";
}
```

**Đọc thành lời:**

1. Làm đồ uống = đun nước, rồi pha. Thứ tự này class cha đã cố định.
2. Pha thế nào thì class cha để trống.
3. Trà điền cách pha trà, cà phê điền cách pha cà phê.

**Bài kiểm tra (unit test):**

```csharp
Assert.Equal("Boil -> Tea", new Tea().Make());
Assert.Equal("Boil -> Coffee", new Coffee().Make());
```

Đọc là: loại nào cũng đun nước trước, chỉ phần sau là khác.

**Công thức nhớ:** Hàm khung + hàm `abstract` để trống

**Trong .NET:** `BackgroundService.ExecuteAsync()`, .NET lo khung, ta viết phần việc cần làm.

**Bài tập:** Thêm sô-cô-la `Chocolate`. Giữ nguyên quy trình, chỉ đổi bước pha.

<details><summary>Xem lời giải</summary>

```csharp
class Chocolate : Drink
{
    protected override string Brew()
        => "Chocolate";
}

// Kiểm tra
Assert.Equal("Boil -> Chocolate", new Chocolate().Make());
```

</details>

## Các cặp dễ nhầm

| Cặp | Khác nhau ở đâu |
| --- | --- |
| Factory Method và Builder | Factory Method: **chọn loại nào** để tạo. Builder: tạo **một thứ qua nhiều bước** |
| Adapter và Decorator | Adapter: **đổi** cách gọi. Decorator: **giữ** cách gọi, thêm việc |
| Adapter và Facade | Adapter: làm cho **khớp**. Facade: làm cho **đơn giản** |
| Strategy và Template Method | Strategy: **chứa** một cách làm, đổi được lúc chạy. Template Method: **kế thừa** từ class cha |
| Decorator và Chain of Responsibility | Decorator: lớp bọc nào cũng làm phần của mình. Chain: **có thể dừng giữa chừng** |

## Công thức nhớ

| Nhóm | Pattern | Công thức |
| --- | --- | --- |
| Khởi tạo | Factory Method | `abstract` + `override Create()` |
| Khởi tạo | Builder | `return this` + `Build()` |
| Khởi tạo | Singleton | `private` hàm tạo + `static Instance` |
| Cấu trúc | Adapter | Interface mới + đối tượng cũ |
| Cấu trúc | Decorator | Cùng interface + bọc đối tượng |
| Cấu trúc | Facade | Nhiều đối tượng + một hàm |
| Hành vi | Strategy | Interface + `Context` |
| Hành vi | Observer | Đăng ký + `Notify()` |
| Hành vi | Chain of Responsibility | `Next` + `Handle()` |
| Hành vi | Template Method | Hàm khung + hàm `abstract` |

## Tự kiểm tra

Đọc tình huống, đoán tên pattern, rồi mới xem đáp án.

1. Cục chuyển ổ cắm điện.
   <details><summary>Đáp án</summary>Adapter</details>
2. Ly trà sữa thêm trân châu, thêm kem, mỗi thứ cộng thêm tiền.
   <details><summary>Đáp án</summary>Decorator</details>
3. Có đơn hàng mới thì tự gửi email và tự trừ kho.
   <details><summary>Đáp án</summary>Observer</details>
4. Nhân viên không duyệt được thì chuyển lên trưởng phòng.
   <details><summary>Đáp án</summary>Chain of Responsibility</details>
5. Chọn trả tiền bằng tiền mặt hay thẻ, đổi lúc nào cũng được.
   <details><summary>Đáp án</summary>Strategy</details>
6. Bấm "Đặt hàng", hệ thống tự kiểm tra kho, thu tiền và giao hàng.
   <details><summary>Đáp án</summary>Facade</details>
7. Cả ứng dụng dùng chung một bản cấu hình.
   <details><summary>Đáp án</summary>Singleton</details>
8. Tạo email: thêm người nhận, thêm tiêu đề, thêm nội dung, rồi mới tạo ra.
   <details><summary>Đáp án</summary>Builder</details>
9. Mọi báo cáo đều có đầu, thân, cuối. Mỗi loại chỉ viết khác phần thân.
   <details><summary>Đáp án</summary>Template Method</details>
10. Class cha cần một bên gửi tin, class con quyết định tạo bên gửi nào.
    <details><summary>Đáp án</summary>Factory Method</details>

## Cách học để viết ra giấy

1. Đọc phần đời thường và phần **Đọc thành lời**, chưa cần nhìn code.
2. Nhìn code, tra bảng từ cho hiểu từng dòng.
3. Che code lại, chỉ nhìn **Công thức nhớ**, tự viết ra giấy.
4. So với code mẫu, chỗ nào sai thì viết lại đúng chỗ đó.
5. Hôm sau viết lại một lần nữa trước khi học pattern mới.

Học trước hoặc ôn lại: [Ôn thi SOLID](../02-solid/on-thi.md).
