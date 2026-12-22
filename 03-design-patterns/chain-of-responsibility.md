# Chain of Responsibility

Nhóm: Behavioral. Ý định: chuyển request qua chuỗi handler; mỗi handler tự xử lý hoặc chuyển tiếp, người gửi không cần biết ai xử lý.

## Vấn đề
Duyệt chi tiêu theo hạn mức bằng `if-else` dồn mọi quy tắc vào một hàm, thêm cấp hoặc đổi thứ tự phải sửa hàm cũ. Ví dụ đời thực: tổng đài chuyển từ nhân viên lên trưởng nhóm rồi quản lý.

```csharp
string Approve(decimal amount) => amount <= 1_000_000 ? "Trưởng nhóm"
    : amount <= 10_000_000 ? "Trưởng phòng" : amount <= 50_000_000 ? "Giám đốc" : "Từ chối";
```

## Sơ đồ

```mermaid
classDiagram
    class Approver {
        <<abstract>>
        -Approver next
        +SetNext(Approver) Approver
        +Handle(decimal) string
    }
    Approver <|-- TeamLead
    Approver <|-- Manager
    Approver <|-- Director
    Approver --> Approver : next
```

## Code

```csharp
public abstract class Approver {
    private Approver? _next;
    public Approver SetNext(Approver next) { _next = next; return next; }
    public virtual string Handle(decimal amount) => _next?.Handle(amount) ?? "Từ chối";
}
public class TeamLead : Approver { public override string Handle(decimal a) => a <= 1_000_000 ? "Trưởng nhóm" : base.Handle(a); }
public class Manager : Approver { public override string Handle(decimal a) => a <= 10_000_000 ? "Trưởng phòng" : base.Handle(a); }
public class Director : Approver { public override string Handle(decimal a) => a <= 50_000_000 ? "Giám đốc" : base.Handle(a); }
var chain = new TeamLead();
chain.SetNext(new Manager()).SetNext(new Director());
```

Biến thể pipeline (middleware): mỗi handler xử lý xong vẫn gọi tiếp `next()`.

## Unit test

```csharp
[Theory]
[InlineData(1_000_000, "Trưởng nhóm")]
[InlineData(5_000_000, "Trưởng phòng")]
[InlineData(100_000_000, "Từ chối")]
public void Handle_RoutesToCorrectApprover(decimal amount, string expected) {
    var chain = new TeamLead();
    chain.SetNext(new Manager()).SetNext(new Director());
    Assert.Equal(expected, chain.Handle(amount));
}
```

## Ưu / nhược

| Ưu | Nhược |
| --- | --- |
| Tách người gửi và người xử lý; dễ thêm/đổi thứ tự | Request có thể không ai xử lý |
| Mỗi handler một trách nhiệm (SRP) | Khó debug chuỗi dài; lắp sai thứ tự cho kết quả sai |

Không dùng khi: chỉ có 1–2 nhánh xử lý cố định hoặc thứ tự luôn bất biến.

## Trong .NET
- ASP.NET Core Middleware: gọi `next()` để chuyển tiếp, không gọi là dừng chuỗi (vd. trả 401).
- `DelegatingHandler` trong `HttpClient` (thêm header, retry, log).
- MediatR `IPipelineBehavior` (validate, log, transaction).

## Bài tập
Xây pipeline kiểm tra đăng ký tài khoản với `IValidationHandler`:
- Các handler: `NotEmptyHandler`, `EmailFormatHandler`, `PasswordStrengthHandler` (≥ 8 ký tự, có số), `EmailNotTakenHandler` (dùng `IUserRepository`).
- Hỗ trợ dừng ở lỗi đầu tiên và chế độ gom tất cả lỗi mà không phải viết lại handler.
- Viết unit test từng handler, cả chuỗi và `EmailNotTakenHandler` bằng fake repo.
