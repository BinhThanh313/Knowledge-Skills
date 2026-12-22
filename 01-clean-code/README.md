# Clean Code

**Clean Code**: code dễ đọc, dễ hiểu, dễ sửa. Code được đọc nhiều hơn viết (khoảng 10:1), code bẩn tạo nợ kỹ thuật (technical debt) và dễ sinh bug.

Boy Scout Rule: sửa chỗ nào thì để nó sạch hơn lúc đầu.

## Đặt tên
- Thể hiện ý định (`elapsedDays`, không phải `d`), tránh viết tắt (`customerAddress`, không phải `custAddr`), không dùng magic number (`OrderStatus.Shipped`, không phải `3`).
- Class là danh từ (`OrderProcessor`), hàm là động từ (`CalculateTotal`), bool dạng câu hỏi (`isActive`, `hasPermission`), nhất quán từ vựng (chỉ dùng `Get`, không trộn `Fetch`/`Retrieve`).
- Quy ước C#: `PascalCase` (class, method, property), `camelCase` (biến, tham số), `_camelCase` (field private), interface bắt đầu bằng `I`.

```csharp
// Trước
List<int[]> Get(List<int[]> l) => l.Where(x => x[0] == 4).ToList();
// Sau
List<Cell> GetFlaggedCells(List<Cell> board) => board.Where(c => c.IsFlagged).ToList();
```

## Hàm
- Nhỏ (dưới ~20 dòng) và chỉ làm một việc (mô tả cần chữ "và" là đang làm nhiều việc).
- 0–2 tham số; trên 3 thì gom thành object (`CreateUser(UserInfo info)`).
- Không side effect ẩn, không flag argument (tách `RenderForPrint()` và `RenderForScreen()`).
- Command–Query Separation: hàm hoặc đổi trạng thái, hoặc trả dữ liệu, không làm cả hai.

```csharp
// Trước: kiểm tra, tính tiền, lưu DB, gửi mail chung một hàm
// Sau: mỗi bước một hàm nhỏ
public void ProcessOrder(Order order) {
    Validate(order);
    order.Total = CalculateTotal(order);
    _orderRepo.Save(order);
    _notifier.SendConfirmation(order);
}
```

## Comment
Code tự nói cái gì và thế nào; comment chỉ giải thích tại sao.
- Nên: lý do quyết định, cảnh báo (`// API giới hạn 1 req/s`), TODO có kế hoạch, XML doc `/// <summary>` cho API công khai.
- Không nên: lặp lại code (`i++; // tăng i`), comment lỗi thời, code bị comment-out, nhật ký sửa đổi (dùng Git).

```csharp
// Trước: // kiểm tra giảm giá
if (c.Age > 60 && c.Orders.Count > 10) { }
// Sau
if (c.IsEligibleForLoyaltyDiscount()) { }
```

## Xử lý lỗi
- Dùng exception thay mã lỗi (`-1`), bắt exception cụ thể, không nuốt lỗi (`catch {}`).
- Không truyền hoặc trả `null` (trả danh sách rỗng `[]` hoặc Null Object).
- Fail fast bằng guard clause để tránh lồng nhiều `if`.

```csharp
// Trước: return null và nuốt lỗi
try { return _repo.Find(id); } catch { return null; }
// Sau
if (id <= 0) throw new ArgumentOutOfRangeException(nameof(id));
return _repo.Find(id) ?? [];
```

## DRY, KISS, YAGNI

| Nguyên tắc | Nghĩa | Ví dụ vi phạm |
| --- | --- | --- |
| DRY (Don't Repeat Yourself) | Mỗi logic chỉ nằm một chỗ | Copy công thức tính thuế ra 5 nơi |
| KISS (Keep It Simple, Stupid) | Chọn cách đơn giản nhất chạy được | Dùng 3 pattern thay cho một câu `if` |
| YAGNI (You Aren't Gonna Need It) | Không làm trước nhu cầu chưa có | Viết sẵn hỗ trợ 5 DB khi chỉ dùng 1 |

Dễ nhầm: DRY không phải gộp mọi đoạn giống nhau. Hai đoạn khác lý do thay đổi thì tách riêng.

## Code smells và Refactoring
**Code smell**: dấu hiệu thiết kế có vấn đề (chưa phải bug).
**Refactoring**: đổi cấu trúc code, giữ nguyên hành vi (cần unit test bảo vệ).

| Smell | Dấu hiệu | Refactor |
| --- | --- | --- |
| Long Method | Hàm quá dài | Extract Method |
| Large Class (God Class) | Class làm mọi thứ | Extract Class |
| Long Parameter List | 5–6 tham số | Introduce Parameter Object |
| Duplicated Code | Copy-paste nhiều nơi | Extract Method |
| Magic Number | `x > 86400` | Replace with Named Constant (`SecondsPerDay`) |
| Switch theo loại lặp lại | `switch (type)` nhiều nơi | Replace Conditional with Polymorphism |
| Feature Envy | Dùng dữ liệu class khác là chính | Move Method |
| Dead Code | Không bao giờ chạy | Xóa |

## Unit test
Cấu trúc AAA: Arrange (chuẩn bị), Act (gọi hàm), Assert (kiểm tra).
Tên test: `Hàm_TìnhHuống_KếtQuả`, ví dụ `Withdraw_AmountExceedsBalance_ThrowsException`.
**F.I.R.S.T**: Fast (nhanh), Independent (độc lập), Repeatable (kết quả ổn định), Self-validating (tự báo pass/fail), Timely (viết cùng hoặc trước code chính).

```csharp
[Fact]
public void CalculateSalary_PartTime_ReturnsHoursTimesRate() {
    var e = new PartTimeEmployee { HoursWorked = 10, HourlyRate = 50_000 }; // Arrange
    var salary = e.CalculateSalary();                                        // Act
    Assert.Equal(500_000, salary);                                           // Assert
}
```

## Câu hỏi hay ra
1. Clean code là gì, vì sao cần?
   - Dễ đọc, dễ hiểu, dễ sửa; đọc nhiều hơn viết (10:1), giảm technical debt, dễ làm việc nhóm.
   - Nêu Boy Scout Rule.
2. Các nguyên tắc viết hàm?
   - Nhỏ, một việc, ít tham số, không side effect, không flag argument, Command–Query Separation.
   - Kèm ví dụ tách `ProcessOrder`.
3. Khi nào nên và không nên viết comment?
   - Nên giải thích tại sao, cảnh báo, TODO, XML doc; tránh lặp code, lỗi thời, comment-out, nhật ký.
4. Phân biệt DRY, KISS, YAGNI?
   - Kẻ bảng định nghĩa và ví dụ vi phạm; thêm ý DRY không gộp hai logic khác lý do đổi.
5. Code smell là gì? Nêu cách refactor.
   - Phân biệt smell và refactoring; nêu 4–5 smell trong bảng (Long Method, God Class, Magic Number, Switch, Feature Envy).

## Bài tập
1. Chỉ ra ít nhất 5 vấn đề và viết lại hàm sau cho sạch:

```csharp
public double calc(List<object[]> d, int t) {
    double r = 0;
    try {
        for (int i = 0; i < d.Count; i++)
            r += (double)d[i][1] * (t == 1 ? 0.1 : t == 2 ? 0.05 : 0);
    } catch { }
    return r;
}
```

2. Viết một unit test AAA cho hàm vừa viết lại.
3. Kẻ lại bảng 5 code smell và cách refactor tương ứng.
