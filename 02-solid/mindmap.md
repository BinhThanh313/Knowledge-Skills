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
- Thay switch bằng interface
  - Thêm Momo: thêm class `IPaymentMethod`, không sửa `PaymentProcessor`
- Strategy, Decorator
  - Strategy: đổi thuật toán qua interface
  - Decorator: bọc object để thêm hành vi

## LSP
- Con thay được cha
  - Liskov Substitution Principle
  - Thay cha bằng con, chương trình vẫn đúng
- Square kế thừa Rectangle là sai
  - Đặt Width=5, Height=4: Area ra 16 thay vì 20
  - Sửa: dùng chung interface `IShape`
- Không ném NotImplementedException
  - Con không làm được việc của cha → kế thừa sai

## ISP
- Interface nhỏ, chuyên biệt
  - Interface Segregation Principle
  - Không ép class implement hàm nó không dùng
- Robot không cần Eat
  - Tách `IWorker` thành `IWorkable` và `IFeedable`
- IEnumerable, ICollection, IList
  - IEnumerable: chỉ duyệt
  - ICollection: thêm Count, Add, Remove
  - IList: thêm truy cập theo index

## DIP
- Phụ thuộc abstraction
  - Dependency Inversion Principle
  - `OrderService` dùng `IOrderRepository`, không dùng `SqlOrderRepository`
- Inject qua constructor
  - Truyền dependency từ ngoài vào, không tự `new`
  - Dễ test: truyền `FakeOrderRepository`
- DIP, DI, IoC Container
  - DIP: nguyên lý
  - DI: kỹ thuật truyền dependency từ ngoài vào
  - IoC Container: công cụ tự tạo và tiêm dependency
