# Chain of Responsibility: ví dụ thực tế

## Vấn đề

Duyệt chi tiêu theo hạn mức bằng `if-else` dồn mọi quy tắc vào một hàm, thêm cấp hoặc đổi thứ tự phải sửa hàm cũ. Ví dụ đời thực: tổng đài chuyển từ nhân viên lên trưởng nhóm rồi quản lý.

```csharp
string Approve(decimal amount) => amount <= 1_000_000 ? "Trưởng nhóm"
    : amount <= 10_000_000 ? "Trưởng phòng" : amount <= 50_000_000 ? "Giám đốc" : "Từ chối";
```

![Tổng đài chuyển cấp và chuỗi duyệt chi tiêu](chain-of-responsibility.svg)

| Vai trò | Đời thực | Trong code |
| --- | --- | --- |
| Client | Khách gọi tới | Nơi gọi `chain.Handle(amount)` |
| Handler | "Người nghe máy" | `Approver` |
| Concrete Handler | Nhân viên, trưởng nhóm, quản lý | `TeamLead`, `Manager`, `Director` |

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
public abstract class Approver(string title, decimal limit)
{
    public const string Rejected = "Từ chối";

    private Approver? _next;

    /// <summary>Trả về <paramref name="next"/> để nối tiếp: a.SetNext(b).SetNext(c).</summary>
    public Approver SetNext(Approver next)
    {
        _next = next;
        return next;
    }

    public string Handle(decimal amount)
    {
        if (amount <= limit) return title;
        return _next?.Handle(amount) ?? Rejected;
    }
}

public sealed class TeamLead() : Approver("Trưởng nhóm", 1_000_000m);
public sealed class Manager() : Approver("Trưởng phòng", 10_000_000m);
public sealed class Director() : Approver("Giám đốc", 50_000_000m);

var chain = new TeamLead();
chain.SetNext(new Manager()).SetNext(new Director());
```

Biến thể pipeline (middleware): mỗi handler xử lý xong vẫn gọi tiếp `next()`.

Code chạy được: [`Approvals.cs`](Approvals.cs)

## Unit test

Test các giá trị ngay tại ranh giới hạn mức, và trường hợp không ai xử lý được.

```csharp
[Theory]
[InlineData(1_000_000, "Trưởng nhóm")]
[InlineData(1_000_001, "Trưởng phòng")]
[InlineData(10_000_000, "Trưởng phòng")]
[InlineData(50_000_000, "Giám đốc")]
[InlineData(50_000_001, "Từ chối")]
public void Handle_FullChain_RoutesToFirstApproverWithinLimit(decimal amount, string expected)
{
    var chain = new TeamLead();
    chain.SetNext(new Manager()).SetNext(new Director());

    Assert.Equal(expected, chain.Handle(amount));
}
```

Test đầy đủ: [`ApprovalTests.cs`](ApprovalTests.cs). Chạy riêng phần này (từ thư mục `03-design-patterns`):

```bash
dotnet test --filter "FullyQualifiedName~Tests.ChainOfResponsibility"
```
