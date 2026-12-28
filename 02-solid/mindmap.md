# SOLID

## SRP
- Một lý do để thay đổi
  - Single Responsibility Principle
  - Mỗi class chỉ phục vụ một nhóm yêu cầu
- Tên chung chung là dấu hiệu
  - `Manager`, `Utils`: dễ ôm nhiều việc
- Tách Employee, Repo, Report
  - Employee: tính lương
  - EmployeeRepo: lưu DB
  - EmployeeReport: in báo cáo

## OCP
- Mở rộng, không sửa code cũ
  - Open/Closed Principle
  - Thêm hành vi bằng class mới
- Thay if/match bằng interface
  - Thêm Momo: thêm class kế thừa `PaymentMethod`, không sửa `PaymentProcessor`
- Strategy, Decorator
  - Strategy: đổi thuật toán qua interface
  - Decorator: bọc object để thêm hành vi

## LSP
- Con thay được cha
  - Liskov Substitution Principle
  - Thay cha bằng con, chương trình vẫn đúng
- Square kế thừa Rectangle là sai
  - Đặt width=5, height=4: area ra 16 thay vì 20
  - Sửa: dùng chung interface `Shape`
- Không ném NotImplementedError
  - Con không làm được việc của cha → kế thừa sai

## ISP
- Interface nhỏ, chuyên biệt
  - Interface Segregation Principle
  - Không ép class implement hàm nó không dùng
- Robot không cần eat
  - Tách `Worker` thành `Workable` và `Feedable`
- Iterable, Sequence, MutableSequence
  - Iterable: chỉ duyệt
  - Sequence: thêm len, truy cập theo index
  - MutableSequence: thêm append, insert, remove

## DIP
- Phụ thuộc abstraction
  - Dependency Inversion Principle
  - `OrderService` dùng `OrderRepository`, không dùng `SqlOrderRepository`
- Inject qua `__init__`
  - Truyền dependency từ ngoài vào, không tự tạo bên trong
  - Dễ test: truyền `FakeOrderRepository`
- DIP, DI, IoC Container
  - DIP: nguyên lý
  - DI: kỹ thuật truyền dependency từ ngoài vào
  - IoC Container: công cụ tự tạo và tiêm dependency
