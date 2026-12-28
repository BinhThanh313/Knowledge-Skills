# Ôn thi SOLID

Bản dễ hiểu của [README](README.md): dịch từ trước, code ngắn, rồi đọc thành lời.

**SOLID là gì?**

> SOLID là 5 nguyên lý giúp code hướng đối tượng dễ sửa, dễ mở rộng và dễ kiểm tra.

| Chữ | Nghĩa | Câu để nhớ |
| --- | --- | --- |
| S - Single Responsibility | Một trách nhiệm | Mỗi class lo **một việc** |
| O - Open/Closed | Mở và đóng | **Thêm** class mới, không **sửa** class cũ |
| L - Liskov Substitution | Thay thế được | Con **thay được** cha mà không sai |
| I - Interface Segregation | Tách interface | Không bắt làm việc **không cần** |
| D - Dependency Inversion | Đảo ngược phụ thuộc | Dựa vào **interface**, không dựa vào class cụ thể |

Trong Python, interface là class kế thừa `ABC` và chỉ có các hàm `@abstractmethod`. Trước mọi đoạn code có `ABC` cần một dòng: `from abc import ABC, abstractmethod`. Các từ khóa khác xem [bảng từ của Python](../03-design-patterns/on-thi.md#từ-phải-nhớ).

## S - Mỗi class một việc

**Đời thường:** trong quán ăn, đầu bếp nấu, thu ngân tính tiền. Đổi cách tính tiền thì đầu bếp không phải học lại.

| Trong code | Nghĩa |
| --- | --- |
| `Employee` | nhân viên |
| `calculate_pay` | tính lương |
| `EmployeeRepo` | nơi lưu nhân viên |
| `save` | lưu |

```python
# Sai: một class vừa tính lương, vừa lưu
class Employee:
    def calculate_pay(self):
        return 100

    def save(self):
        print("Đã lưu")
```

```python
# Đúng: tách ra, mỗi class một việc
class Employee:
    def calculate_pay(self):
        return 100


class EmployeeRepo:
    def save(self, employee):
        print("Đã lưu")
```

**Đọc thành lời:** nhân viên chỉ biết tính lương. Muốn lưu thì nhờ `EmployeeRepo`.

**Dấu hiệu sai:** tả class phải dùng chữ "và", ví dụ "tính lương **và** lưu".

## O - Thêm mới, không sửa cũ

**Đời thường:** ổ cắm điện. Mua thêm quạt thì cắm vào, không phải đục tường.

| Trong code | Nghĩa |
| --- | --- |
| `Payment` | bản yêu cầu cho mọi cách trả tiền |
| `pay` | trả tiền |
| `Cash` | tiền mặt |
| `Shop` | cửa hàng |

```python
# Sai: thêm cách trả tiền mới là phải sửa hàm này
class Shop:
    def pay(self, kind):
        if kind == "cash":
            return "Cash"
        if kind == "momo":
            return "Momo"
        return "Error"
```

```python
# Đúng: thêm cách mới thì chỉ viết thêm class
class Payment(ABC):
    @abstractmethod
    def pay(self): ...


class Cash(Payment):
    def pay(self):
        return "Cash"


class Momo(Payment):
    def pay(self):
        return "Momo"


class Shop:
    def pay(self, payment):
        return payment.pay()
```

**Đọc thành lời:** cửa hàng nhận bất kỳ cách trả tiền nào, miễn là trả được. Có thêm cách mới thì cửa hàng không đổi.

**Dấu hiệu sai:** `if` hoặc `match` theo loại, cứ thêm loại là phải sửa.

## L - Con thay được cha

**Đời thường:** thuê xe có tài xế. Đổi tài xế khác thì xe vẫn phải chạy đúng.

| Trong code | Nghĩa |
| --- | --- |
| `Rectangle` | hình chữ nhật |
| `Square` | hình vuông |
| `width`, `height` | chiều rộng, chiều cao |
| `area` | diện tích |
| `set_width` | đặt chiều rộng |

```python
# Sai: hình vuông kế thừa hình chữ nhật
class Rectangle:
    def set_width(self, value):
        self.width = value

    def set_height(self, value):
        self.height = value

    def area(self):
        return self.width * self.height


class Square(Rectangle):
    def set_width(self, value):
        self.width = value
        self.height = value

    def set_height(self, value):
        self.width = value
        self.height = value
```

**Đọc thành lời:** hình vuông đặt cạnh này thì cạnh kia đổi theo. Đặt rộng 5, cao 4, ta chờ 5 x 4 = **20**. Nhưng hình vuông thành 4 x 4 = **16**. Con thay cha mà ra kết quả sai.

```python
# Đúng: hai hình ngang hàng, cùng biết tính diện tích
class Shape(ABC):
    @abstractmethod
    def area(self): ...


class Rectangle(Shape):
    def __init__(self, width, height):
        self.width = width
        self.height = height

    def area(self):
        return self.width * self.height


class Square(Shape):
    def __init__(self, side):
        self.side = side

    def area(self):
        return self.side * self.side
```

`Shape` là "hình", `side` là "cạnh".

**Dấu hiệu sai:** class con ném lỗi `NotImplementedError` vì không làm được việc của cha.

## I - Không bắt làm việc không cần

**Đời thường:** robot không ăn cơm, đừng bắt robot ký giấy đăng ký suất ăn.

| Trong code | Nghĩa |
| --- | --- |
| `Workable` | làm việc được |
| `Feedable` | ăn được |
| `Human` | con người |

```python
# Sai: robot bị bắt phải có hàm eat
class Worker(ABC):
    @abstractmethod
    def work(self): ...

    @abstractmethod
    def eat(self): ...
```

```python
# Đúng: tách nhỏ, ai cần gì thì nhận cái đó
class Workable(ABC):
    @abstractmethod
    def work(self): ...


class Feedable(ABC):
    @abstractmethod
    def eat(self): ...


class Human(Workable, Feedable):
    def work(self):
        print("Làm việc")

    def eat(self):
        print("Ăn")


class Robot(Workable):
    def work(self):
        print("Làm việc")
```

**Đọc thành lời:** người vừa làm vừa ăn nên nhận cả hai. Robot chỉ làm nên chỉ nhận một.

**Dấu hiệu sai:** có hàm phải để trống hoặc ném lỗi vì không dùng tới.

## D - Dựa vào interface

**Đời thường:** đèn dùng ổ cắm chung, không hàn thẳng vào nhà máy điện. Đổi nguồn điện thì đèn vẫn sáng.

| Trong code | Nghĩa |
| --- | --- |
| `OrderRepo` | bản yêu cầu cho nơi lưu đơn hàng |
| `SqlOrderRepo` | nơi lưu thật, trong cơ sở dữ liệu |
| `FakeOrderRepo` | nơi lưu giả, dùng để kiểm tra |
| `OrderService` | nơi xử lý đơn hàng |
| `place` | đặt hàng |

```python
# Sai: tự tạo bên trong, dính chặt vào SQL
class OrderService:
    def __init__(self):
        self.repo = SqlOrderRepo()
```

```python
# Đúng: nhận từ bên ngoài, qua interface
class OrderRepo(ABC):
    @abstractmethod
    def save(self, order): ...


class OrderService:
    def __init__(self, repo):
        self.repo = repo

    def place(self, order):
        self.repo.save(order)
```

**Đọc thành lời:** nơi xử lý đơn hàng chỉ cần một chỗ lưu được. Chỗ đó là thật hay giả thì người bên ngoài đưa vào.

Nhờ vậy mà kiểm tra được, không cần cơ sở dữ liệu thật:

```python
class FakeOrderRepo(OrderRepo):
    def save(self, order):
        self.saved = order


# Kiểm tra
fake = FakeOrderRepo()
OrderService(fake).place("A1")
assert fake.saved == "A1"
```

**Ba từ dễ nhầm:**

| Từ | Là gì |
| --- | --- |
| DIP | **Nguyên lý**: dựa vào interface |
| DI | **Cách làm**: đưa đối tượng từ ngoài vào, thường qua hàm tạo |
| IoC Container | **Công cụ**: tự tạo và tự đưa vào giúp ta |

## Tự kiểm tra

Đoán xem đoạn mô tả vi phạm chữ nào, rồi mới mở đáp án.

1. Class `User` vừa kiểm tra mật khẩu, vừa gửi email, vừa ghi file.
   <details><summary>Đáp án</summary>S: một class ôm ba việc.</details>
2. Chim cánh cụt kế thừa `Bird`, gọi `fly()` thì báo lỗi.
   <details><summary>Đáp án</summary>L: con không thay được cha.</details>
3. Thêm loại giảm giá mới là phải thêm một `if` vào hàm tính tiền.
   <details><summary>Đáp án</summary>O: phải sửa code cũ. Dùng Strategy để sửa.</details>
4. Máy in thường phải viết hàm `scan()` và `fax()` để trống.
   <details><summary>Đáp án</summary>I: interface quá lớn.</details>
5. Trong `ReportService` có dòng `sqlite3.connect(...)`, nên không kiểm tra được nếu thiếu cơ sở dữ liệu.
   <details><summary>Đáp án</summary>D: dính chặt vào class cụ thể.</details>

Học tiếp: [Ôn thi 10 design pattern](../03-design-patterns/on-thi.md).
