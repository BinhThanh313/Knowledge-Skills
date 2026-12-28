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

**Từ của Python.** Khi thi phải viết đúng, không đổi được:

| Trong code | Nghĩa |
| --- | --- |
| `class A(B)` | A làm theo B, hoặc A là con của B |
| `ABC` | đánh dấu class này là bản yêu cầu (interface) hoặc còn phần để trống |
| `@abstractmethod` | để trống, class con phải viết |
| `...` hoặc `pass` | chưa có nội dung |
| `def` | khai báo một hàm |
| `__init__` | hàm tạo, chạy lúc tạo đối tượng |
| `self` | chính đối tượng đang chạy |
| `self.x = 1` | cất giá trị vào trong đối tượng |
| `Coffee()` | tạo đối tượng, không cần chữ `new` |
| `return self` | trả về chính nó |
| `super()` | gọi sang class cha |
| `cls` | chính class đó, không phải đối tượng |
| `__new__` | bước tạo ra đối tượng, chạy trước `__init__` |
| `_ten` | dấu `_` ở đầu: chỉ dùng bên trong, bên ngoài đừng đụng vào |
| `None` | không có gì |
| `is` | là cùng một đối tượng |
| `True`, `False` | đúng, sai |

> Trước mọi đoạn code có `ABC` cần một dòng: `from abc import ABC, abstractmethod`. Viết một lần ở đầu bài.

> `interface` không phải từ khóa của Python. Muốn có interface thì viết class kế thừa `ABC`, bên trong toàn `@abstractmethod`.

**Từ trong phần lý thuyết:**

| Từ | Nghĩa |
| --- | --- |
| `object, instance` | đối tượng cụ thể, tạo ra từ class |
| `constructor` | hàm tạo, trong Python là `__init__` |
| `implement` | làm theo một interface |
| `implementation` | class làm theo interface đó |
| `subsystem` | các bộ phận nhỏ bên trong |
| `composition` | chứa một đối tượng khác bên trong mình |
| `inheritance` | kế thừa, quan hệ cha con |

**Từ trong bài kiểm tra (unit test):**

| Trong code | Nghĩa |
| --- | --- |
| `assert a == b` | a phải bằng b |
| `assert x` | x phải đúng |
| `assert a is b` | a và b là cùng một đối tượng |
| `assert type(x) is A` | x phải thuộc loại A |

> Các tên còn lại như `Product`, `Milk`, `Handler` là do người viết tự đặt. Đổi sang tiếng Việt thì code vẫn đúng. Riêng tên 10 pattern phải nhớ bằng tiếng Anh.

## 1. Factory Method

**Nhóm khởi tạo.** Nghĩa: hàm nhà máy. Giao việc tạo đối tượng cho class con.

**Đời thường:** bạn gọi món, đầu bếp phụ trách món nào thì làm món đó.

| Trong code | Nghĩa |
| --- | --- |
| `Product` | bản yêu cầu cho sản phẩm |
| `ProductA` | sản phẩm loại A |
| `Factory` | nhà máy |
| `FactoryA` | nhà máy làm ra loại A |
| `create` | tạo |

```python
class Product(ABC):
    pass


class ProductA(Product):
    pass


class Factory(ABC):
    @abstractmethod
    def create(self): ...


class FactoryA(Factory):
    def create(self):
        return ProductA()
```

**Đọc thành lời:**

1. Có một loại hàng chung là sản phẩm. Loại A là một sản phẩm.
2. Nhà máy cha nói: "phải có hàm tạo", nhưng để trống.
3. Nhà máy A điền vào: tạo ra sản phẩm A.

**Bài kiểm tra (unit test):**

```python
assert type(FactoryA().create()) is ProductA
```

Đọc là: nhà máy A tạo ra thì phải là sản phẩm A.

**Công thức nhớ:** `@abstractmethod` + class con viết `create()`

**Trong Python:** `__iter__`, mỗi loại danh sách tự tạo bộ duyệt của mình cho `for`.

**Bài tập:** Thêm sản phẩm B và nhà máy B. Kiểm tra nhà máy B tạo đúng loại B.

<details><summary>Xem lời giải</summary>

```python
class ProductB(Product):
    pass


class FactoryB(Factory):
    def create(self):
        return ProductB()


# Kiểm tra
assert type(FactoryB().create()) is ProductB
```

</details>

## 2. Builder

**Nhóm khởi tạo.** Nghĩa: người xây dựng. Tạo đối tượng từng bước.

**Đời thường:** mua bánh mì, chọn từng loại nhân, chọn xong người bán mới làm.

| Trong code | Nghĩa |
| --- | --- |
| `Pizza` | bánh pizza |
| `PizzaBuilder` | thợ làm pizza |
| `cheese` | phô mai |
| `add_cheese` | thêm phô mai |
| `build` | hoàn thành, tạo ra bánh |

```python
class Pizza:
    def __init__(self, cheese):
        self.cheese = cheese


class PizzaBuilder:
    def __init__(self):
        self.cheese = False

    def add_cheese(self):
        self.cheese = True
        return self

    def build(self):
        return Pizza(self.cheese)
```

**Đọc thành lời:**

1. Bánh pizza có thể có phô mai hoặc không.
2. Thợ nghe "thêm phô mai" thì ghi nhớ lại, rồi trả về chính mình để nghe yêu cầu tiếp.
3. Nghe "hoàn thành" thì mới làm ra cái bánh đúng như đã ghi.

**Bài kiểm tra (unit test):**

```python
pizza = PizzaBuilder().add_cheese().build()
assert pizza.cheese
```

Đọc là: đã gọi thêm phô mai thì bánh phải có phô mai.

**Công thức nhớ:** `return self` + `build()`

**Trong Python:** `ArgumentParser` thêm từng tham số dòng lệnh, `EmailMessage` thêm từng phần của email.

**Bài tập:** Thêm hàm `add_meat()` (thêm thịt). Kiểm tra bánh có cả thịt và phô mai.

<details><summary>Xem lời giải</summary>

```python
class Pizza:
    def __init__(self, cheese, meat):
        self.cheese = cheese
        self.meat = meat


class PizzaBuilder:
    def __init__(self):
        self.cheese = False
        self.meat = False

    def add_cheese(self):
        self.cheese = True
        return self

    def add_meat(self):
        self.meat = True
        return self

    def build(self):
        return Pizza(self.cheese, self.meat)


# Kiểm tra
pizza = PizzaBuilder().add_cheese().add_meat().build()
assert pizza.cheese
assert pizza.meat
```

</details>

## 3. Singleton

**Nhóm khởi tạo.** Nghĩa: đơn chiếc. Cả chương trình chỉ có một đối tượng.

**Đời thường:** một nước chỉ có một chính phủ. Trong ứng dụng, mọi nơi dùng chung một bản cấu hình.

| Trong code | Nghĩa |
| --- | --- |
| `Singleton` | class chỉ có một đối tượng |
| `_instance` | đối tượng duy nhất đó |
| `cls._instance` | biến của class, mọi nơi dùng chung |

```python
class Singleton:
    _instance = None

    def __new__(cls):
        if cls._instance is None:
            cls._instance = super().__new__(cls)
        return cls._instance
```

**Đọc thành lời:**

1. Lúc đầu `_instance` là `None`, tức là chưa có cái nào.
2. Ai gọi `Singleton()` thì `__new__` chạy. Chưa có thì tạo một cái và cất vào `_instance`.
3. Có rồi thì trả lại đúng cái đó, không tạo thêm.

Bản ngắn này đủ để viết ra giấy. Khi nhiều luồng chạy cùng lúc thì cần thêm `threading.Lock`, xem [ví dụ đầy đủ](design_patterns/singleton/example/README.md).

**Bài kiểm tra (unit test):**

```python
assert Singleton() is Singleton()
```

Đọc là: lấy hai lần phải ra cùng một cái.

**Công thức nhớ:** `_instance` + `__new__`

**Trong Python:** module. `import` ở đâu cũng ra cùng một cái.

**Bài tập:** Lấy đối tượng ở hai nơi khác nhau. Kiểm tra đó là cùng một cái.

<details><summary>Xem lời giải</summary>

```python
first = Singleton()
second = Singleton()

assert first is second
```

</details>

## 4. Adapter

**Nhóm cấu trúc.** Nghĩa: bộ chuyển đổi. Đổi cách gọi cũ thành cách gọi ta cần.

**Đời thường:** cục chuyển ổ cắm điện.

| Trong code | Nghĩa |
| --- | --- |
| `Target` | cách gọi mà ta cần |
| `request` | yêu cầu, gọi |
| `OldClass` | class cũ |
| `old_request` | cách gọi cũ |
| `Adapter` | bộ chuyển đổi |

```python
class Target(ABC):
    @abstractmethod
    def request(self): ...


class OldClass:
    def old_request(self):
        return "OK"


class Adapter(Target):
    def __init__(self):
        self.old = OldClass()

    def request(self):
        return self.old.old_request()
```

**Đọc thành lời:**

1. Ta cần hàm tên `request`.
2. Class cũ làm được việc, nhưng hàm lại tên `old_request`.
3. Bộ chuyển có hàm `request` như ta cần, bên trong gọi sang `old_request`.

**Bài kiểm tra (unit test):**

```python
assert Adapter().request() == "OK"
```

Đọc là: gọi theo cách mới vẫn nhận được kết quả của class cũ.

**Công thức nhớ:** Interface mới + đối tượng cũ bên trong

**Trong Python:** `io.TextIOWrapper`, chuyển dữ liệu byte thành chữ.

**Bài tập:** Có thêm một máy in cũ `OldPrinter`. Viết bộ chuyển để gọi được bằng `request()`.

<details><summary>Xem lời giải</summary>

```python
class OldPrinter:
    def print_text(self):
        return "Print"


class PrinterAdapter(Target):
    def __init__(self):
        self.printer = OldPrinter()

    def request(self):
        return self.printer.print_text()


# Kiểm tra
assert PrinterAdapter().request() == "Print"
```

</details>

## 5. Decorator

**Nhóm cấu trúc.** Nghĩa: người trang trí. Bọc thêm bên ngoài để thêm việc.

**Đời thường:** cà phê thêm sữa, thêm đường. Vẫn là cà phê, chỉ thêm vị và thêm tiền.

| Trong code | Nghĩa |
| --- | --- |
| `Drink` | bản yêu cầu: đồ uống phải có giá |
| `Coffee` | cà phê |
| `Milk` | lớp bọc thêm sữa |
| `cost` | giá |

```python
class Drink(ABC):
    @abstractmethod
    def cost(self): ...


class Coffee(Drink):
    def cost(self):
        return 10


class Milk(Drink):
    def __init__(self, drink):
        self.drink = drink

    def cost(self):
        return self.drink.cost() + 5
```

**Đọc thành lời:**

1. Cà phê giá 10.
2. Ly thêm sữa **cũng là** đồ uống, và **chứa** một ly đồ uống bên trong.
3. Giá của nó = giá ly bên trong + 5.

**Bài kiểm tra (unit test):**

```python
assert Milk(Coffee()).cost() == 15
```

Đọc là: cà phê 10 thêm sữa 5 thì phải bằng 15. Đọc `Milk(Coffee())` từ trong ra ngoài.

**Công thức nhớ:** Cùng interface + bọc đối tượng bên trong

**Trong Python:** `GzipFile` bọc thêm việc nén, `BufferedWriter` bọc thêm việc gom dữ liệu.

**Bài tập:** Thêm lớp đường `Sugar` giá 2. Cà phê sữa đường phải có giá 17.

<details><summary>Xem lời giải</summary>

```python
class Sugar(Drink):
    def __init__(self, drink):
        self.drink = drink

    def cost(self):
        return self.drink.cost() + 2


# Kiểm tra: 10 + 5 + 2 = 17
assert Sugar(Milk(Coffee())).cost() == 17
```

</details>

## 6. Facade

**Nhóm cấu trúc.** Nghĩa: mặt tiền. Một hàm đơn giản, bên trong lo nhiều việc.

**Đời thường:** bấm một nút, cả tivi và loa cùng bật.

| Trong code | Nghĩa |
| --- | --- |
| `TV` | tivi |
| `Speaker` | loa |
| `on` | bật |
| `Facade` | bộ điều khiển chung |
| `watch` | xem phim |

```python
class TV:
    def on(self):
        return "TV"


class Speaker:
    def on(self):
        return "Speaker"


class Facade:
    def __init__(self):
        self.tv = TV()
        self.speaker = Speaker()

    def watch(self):
        return self.tv.on() + self.speaker.on()
```

**Đọc thành lời:**

1. Tivi và loa, mỗi cái tự biết cách bật.
2. Bộ điều khiển chứa cả hai.
3. Gọi "xem phim" một lần, nó bật lần lượt từng cái.

**Bài kiểm tra (unit test):**

```python
assert Facade().watch() == "TVSpeaker"
```

Đọc là: gọi một hàm, cả hai cái đều phải được bật. Hai chữ dính liền vì dấu `+` nối chúng lại.

**Công thức nhớ:** Nhiều đối tượng + một hàm điều khiển

**Trong Python:** `Path.read_text()`, một dòng lo hết việc mở, đọc và đóng file.

**Bài tập:** Thêm máy chiếu `Projector`. Một lệnh phải bật cả ba.

<details><summary>Xem lời giải</summary>

```python
class Projector:
    def on(self):
        return "Projector"


class Facade:
    def __init__(self):
        self.tv = TV()
        self.speaker = Speaker()
        self.projector = Projector()

    def watch(self):
        return self.tv.on() + self.speaker.on() + self.projector.on()


# Kiểm tra
assert Facade().watch() == "TVSpeakerProjector"
```

</details>

## 7. Strategy

**Nhóm hành vi.** Nghĩa: chiến lược, cách làm. Có nhiều cách, chọn một cách để dùng, đổi được lúc đang chạy.

**Đời thường:** bản đồ cho chọn đi ô tô hay xe máy.

| Trong code | Nghĩa |
| --- | --- |
| `Strategy` | bản yêu cầu cho mọi cách đi |
| `execute` | thực hiện |
| `Car` | ô tô |
| `Bike` | xe máy |
| `Context` | nơi sử dụng, ở đây là bản đồ |
| `run` | chạy |

```python
class Strategy(ABC):
    @abstractmethod
    def execute(self): ...


class Car(Strategy):
    def execute(self):
        return "Car"


class Bike(Strategy):
    def execute(self):
        return "Bike"


class Context:
    def __init__(self, strategy):
        self.strategy = strategy

    def run(self):
        return self.strategy.execute()
```

**Đọc thành lời:**

1. Cách đi nào cũng phải thực hiện được.
2. Ô tô và xe máy, mỗi cái làm theo kiểu của mình.
3. Bản đồ giữ một cách đi. Khi chạy, nó gọi cách đang được chọn.

**Bài kiểm tra (unit test):**

```python
ctx = Context(Car())
assert ctx.run() == "Car"

ctx.strategy = Bike()
assert ctx.run() == "Bike"
```

Đọc là: chọn ô tô thì ra ô tô, đổi sang xe máy thì ra xe máy.

**Công thức nhớ:** Interface + `Context` (nơi sử dụng)

**Trong Python:** `sorted(ds, key=...)`, đưa cách sắp xếp vào hàm `sorted`.

**Bài tập:** Thêm cách đi xe buýt `Bus`. Kiểm tra đổi sang được.

<details><summary>Xem lời giải</summary>

```python
class Bus(Strategy):
    def execute(self):
        return "Bus"


# Kiểm tra
ctx = Context(Car())
ctx.strategy = Bus()
assert ctx.run() == "Bus"
```

</details>

## 8. Observer

**Nhóm hành vi.** Nghĩa: người quan sát. Có chuyện mới thì tự báo cho mọi người đã đăng ký.

**Đời thường:** đăng ký kênh YouTube, có video mới là được báo.

| Trong code | Nghĩa |
| --- | --- |
| `Subject` | nơi phát tin |
| `listeners` | danh sách người đang nghe |
| `subscribe` | đăng ký nghe |
| `unsubscribe` | hủy đăng ký |
| `notify` | báo tin |
| `listener()` | gọi người nghe, tức là chạy hàm họ đã đăng ký |
| `received` | những tin đã nhận |

```python
class Subject:
    def __init__(self):
        self.listeners = []

    def subscribe(self, listener):
        self.listeners.append(listener)

    def unsubscribe(self, listener):
        self.listeners.remove(listener)

    def notify(self):
        for listener in self.listeners:
            listener()
```

**Đọc thành lời:**

1. Kênh giữ một danh sách người nghe, lúc đầu trống.
2. Đăng ký là thêm vào danh sách, hủy là bỏ ra khỏi danh sách.
3. Gọi `notify` thì đi qua từng người trong danh sách và báo cho họ. Danh sách trống thì không báo ai, cũng không bị lỗi.

**Bài kiểm tra (unit test):**

```python
subject = Subject()
received = []


def listener():
    received.append("tin mới")


subject.subscribe(listener)
subject.notify()

assert received == ["tin mới"]
```

Đọc là: lúc đầu chưa nhận tin nào. Đăng ký "có tin thì ghi lại". Kênh báo tin, thì phải ghi được một tin. Chú ý viết `subscribe(listener)`, không viết `listener()`: ta đưa hàm cho kênh, chưa chạy nó.

**Công thức nhớ:** Danh sách người nghe + `notify()` gọi từng người

**Trong Python:** `Logger.addHandler()`, có dòng log mới thì mọi handler đều được báo.

**Bài tập:** Đăng ký rồi hủy đăng ký. Người đã hủy không được nhận tin nữa.

<details><summary>Xem lời giải</summary>

```python
subject = Subject()
received = []


def listener():
    received.append("tin mới")


subject.subscribe(listener)
subject.notify()  # nhận được, có 1 tin

subject.unsubscribe(listener)
subject.notify()  # đã hủy, vẫn chỉ có 1 tin

assert len(received) == 1
```

Phải đặt tên cho hàm (`listener`) để lúc hủy còn biết là hủy cái nào.

</details>

## 9. Chain of Responsibility

**Nhóm hành vi.** Nghĩa: chuỗi trách nhiệm. Xử lý được thì xử lý, không được thì chuyển người kế tiếp.

**Đời thường:** nhân viên không giải quyết được thì chuyển lên quản lý.

| Trong code | Nghĩa |
| --- | --- |
| `Handler` | người xử lý |
| `next` | người kế tiếp |
| `handle` | xử lý |
| `Staff` | nhân viên |
| `Manager` | quản lý |
| `Reject` | từ chối |
| `next=None` | không đưa vào thì coi như không có ai kế tiếp |

```python
class Handler(ABC):
    def __init__(self, next=None):
        self.next = next

    @abstractmethod
    def handle(self, n): ...


class Staff(Handler):
    def handle(self, n):
        if n <= 100:
            return "Staff"
        if self.next is None:
            return "Reject"
        return self.next.handle(n)


class Manager(Handler):
    def handle(self, n):
        return "Manager"
```

**Đọc thành lời:**

1. Người xử lý nào cũng biết người kế tiếp là ai, và phải có hàm xử lý.
2. Nhân viên: số từ 100 trở xuống thì tự làm.
3. Lớn hơn 100 thì chuyển người kế tiếp. Không có ai kế tiếp thì từ chối.
4. Quản lý: việc nào cũng nhận.

Phần khó nhất là hàm `handle` của nhân viên, đọc từng dòng:

| Trong code | Nghĩa |
| --- | --- |
| `if n <= 100: return "Staff"` | n từ 100 trở xuống thì tự làm, xong luôn |
| `if self.next is None: return "Reject"` | không có ai kế tiếp thì từ chối |
| `return self.next.handle(n)` | còn lại thì nhờ người kế tiếp xử lý |

**Bài kiểm tra (unit test):**

```python
staff = Staff(Manager())

assert staff.handle(50) == "Staff"
assert staff.handle(200) == "Manager"
```

Đọc là: số 50 thì nhân viên làm. Số 200 quá sức nên quản lý làm.

**Công thức nhớ:** `next` + `handle()`

**Trong Python:** Middleware của Django và FastAPI, yêu cầu đi qua từng trạm.

**Bài tập:** Thêm cấp giám đốc `Director`. Quản lý chỉ làm tới 1000, hơn nữa thì chuyển giám đốc.

<details><summary>Xem lời giải</summary>

```python
class Manager(Handler):
    def handle(self, n):
        if n <= 1000:
            return "Manager"
        if self.next is None:
            return "Reject"
        return self.next.handle(n)


class Director(Handler):
    def handle(self, n):
        return "Director"


# Kiểm tra
staff = Staff(Manager(Director()))

assert staff.handle(5000) == "Director"
```

Phải sửa cả quản lý, vì trước đó quản lý nhận hết mọi việc nên không bao giờ chuyển tiếp.

</details>

## 10. Template Method

**Nhóm hành vi.** Nghĩa: khuôn mẫu. Class cha giữ thứ tự các bước, class con điền nội dung.

**Đời thường:** pha trà hay cà phê đều phải đun nước trước, chỉ khác bước pha.

| Trong code | Nghĩa |
| --- | --- |
| `Drink` | đồ uống |
| `make` | làm |
| `Boil` | đun nước |
| `brew` | pha |
| `Tea` | trà |
| `Coffee` | cà phê |

```python
class Drink(ABC):
    def make(self):
        return "Boil -> " + self.brew()

    @abstractmethod
    def brew(self): ...


class Tea(Drink):
    def brew(self):
        return "Tea"


class Coffee(Drink):
    def brew(self):
        return "Coffee"
```

**Đọc thành lời:**

1. Làm đồ uống = đun nước, rồi pha. Thứ tự này class cha đã cố định.
2. Pha thế nào thì class cha để trống.
3. Trà điền cách pha trà, cà phê điền cách pha cà phê.

**Bài kiểm tra (unit test):**

```python
assert Tea().make() == "Boil -> Tea"
assert Coffee().make() == "Boil -> Coffee"
```

Đọc là: loại nào cũng đun nước trước, chỉ phần sau là khác.

**Công thức nhớ:** Hàm khung + hàm `@abstractmethod` để trống

**Trong Python:** `Thread.run()`, Python lo khung, ta viết phần việc cần làm.

**Bài tập:** Thêm sô-cô-la `Chocolate`. Giữ nguyên quy trình, chỉ đổi bước pha.

<details><summary>Xem lời giải</summary>

```python
class Chocolate(Drink):
    def brew(self):
        return "Chocolate"


# Kiểm tra
assert Chocolate().make() == "Boil -> Chocolate"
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
| Khởi tạo | Factory Method | `@abstractmethod` + class con viết `create()` |
| Khởi tạo | Builder | `return self` + `build()` |
| Khởi tạo | Singleton | `_instance` + `__new__` |
| Cấu trúc | Adapter | Interface mới + đối tượng cũ |
| Cấu trúc | Decorator | Cùng interface + bọc đối tượng |
| Cấu trúc | Facade | Nhiều đối tượng + một hàm |
| Hành vi | Strategy | Interface + `Context` |
| Hành vi | Observer | Danh sách người nghe + `notify()` |
| Hành vi | Chain of Responsibility | `next` + `handle()` |
| Hành vi | Template Method | Hàm khung + hàm `@abstractmethod` |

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
