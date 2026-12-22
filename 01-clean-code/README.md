# 01 · Clean Code

> Cheatsheet ôn thi tự luận. Mỗi mục theo khung: **Định nghĩa → Vấn đề → Ví dụ → Khi nào không áp dụng.**
> Code mẫu viết bằng C#, đủ ngắn để chép tay.

## Mục lục

1. [Clean Code là gì?](#1-clean-code-là-gì)
2. [Đặt tên có ý nghĩa](#2-đặt-tên-có-ý-nghĩa)
3. [Hàm (Functions)](#3-hàm-functions)
4. [Comment](#4-comment)
5. [Xử lý lỗi](#5-xử-lý-lỗi)
6. [DRY, KISS, YAGNI](#6-dry-kiss-yagni)
7. [Code smells & Refactoring](#7-code-smells--refactoring)
8. [Clean code trong unit test](#8-clean-code-trong-unit-test)
9. [Câu hỏi tự luận thường gặp](#9-câu-hỏi-tự-luận-thường-gặp)
10. [Bài luyện viết tay](#10-bài-luyện-viết-tay)

---

## 1. Clean Code là gì?

**Định nghĩa:** Code sạch là code **dễ đọc, dễ hiểu, dễ thay đổi** đối với người khác (và chính mình sau này). Nó làm đúng việc, và đọc lên thấy rõ ý định của người viết.

**Vì sao quan trọng:**
- Code được **đọc nhiều hơn viết** rất nhiều lần (Robert C. Martin ước tính tỉ lệ hơn 10:1).
- Code bẩn làm mỗi lần sửa chậm hơn và dễ sinh bug hơn. Đó là **technical debt** (nợ kỹ thuật).
- Làm việc nhóm: người khác phải hiểu được code để review, sửa lỗi, mở rộng.

**Đặc điểm của code sạch:**

| Đặc điểm | Ý nghĩa |
|----------|---------|
| Dễ đọc | Đọc như văn xuôi, tên gọi tự giải thích |
| Đơn giản | Không phức tạp hơn mức cần thiết |
| Không lặp | Mỗi logic chỉ viết một chỗ |
| Có test | Có unit test chứng minh nó chạy đúng |
| Nhỏ, tập trung | Mỗi hàm / class làm một việc |

**Quy tắc hướng đạo sinh (Boy Scout Rule):** *"Rời khỏi code sạch hơn lúc bạn đến."* Mỗi lần sửa code, cải thiện thêm một chút (đổi tên biến khó hiểu, tách hàm dài).

---

## 2. Đặt tên có ý nghĩa

**Nguyên tắc:** Tên phải trả lời được: *nó là gì, làm gì, dùng để làm gì*. Nếu tên cần comment để giải thích thì tên đó chưa tốt.

| Quy tắc | ❌ Tệ | ✅ Tốt |
|---------|-------|--------|
| Thể hiện ý định | `int d;` | `int elapsedDays;` |
| Tránh viết tắt khó hiểu | `custAddr`, `tmp2` | `customerAddress` |
| Không dùng "magic number" | `if (status == 3)` | `if (status == OrderStatus.Shipped)` |
| Tên class là **danh từ** | `ProcessOrder` | `OrderProcessor` |
| Tên hàm là **động từ** | `Total()` | `CalculateTotal()` |
| Tên bool là câu hỏi có/không | `flag`, `check` | `isActive`, `hasPermission` |
| Nhất quán từ vựng | `Fetch`, `Get`, `Retrieve` lẫn lộn | Chọn một: `Get` |

**Ví dụ trước / sau:**

```csharp
// ❌ Trước: phải đoán ý nghĩa từng biến
public List<int[]> Get(List<int[]> l)
{
    var r = new List<int[]>();
    foreach (var x in l)
        if (x[0] == 4) r.Add(x);
    return r;
}

// ✅ Sau: đọc là hiểu
public List<Cell> GetFlaggedCells(List<Cell> gameBoard)
{
    var flaggedCells = new List<Cell>();
    foreach (var cell in gameBoard)
        if (cell.IsFlagged) flaggedCells.Add(cell);
    return flaggedCells;
}
```

**Quy ước đặt tên trong C#:**
- `PascalCase`: class, method, property (`OrderService`, `CalculateTotal`)
- `camelCase`: biến cục bộ, tham số (`totalPrice`)
- `_camelCase`: field private (`_orderRepository`)
- Interface bắt đầu bằng `I` (`IOrderRepository`)

---

## 3. Hàm (Functions)

**Các quy tắc chính:**

1. **Nhỏ.** Lý tưởng là vài dòng đến khoảng 20 dòng. Hàm dài là dấu hiệu nó đang làm nhiều việc.
2. **Chỉ làm một việc (Do one thing).** Mẹo kiểm tra: nếu mô tả hàm cần chữ "**và**" thì nó đang làm nhiều hơn một việc.
3. **Ít tham số.** 0–2 tham số là tốt, 3 là nhiều, hơn 3 thì gom vào một object.
4. **Không có tác dụng phụ ẩn (side effect).** Hàm tên `CheckPassword` thì không được lén khởi tạo session.
5. **Không dùng tham số cờ (flag argument).** `Render(true)` khó hiểu; tách thành `RenderForPrint()` và `RenderForScreen()`.
6. **Command–Query Separation:** hàm hoặc *làm gì đó* (thay đổi trạng thái), hoặc *trả lời gì đó* (trả về giá trị), không làm cả hai.

**Ví dụ: tách hàm làm nhiều việc**

```csharp
// ❌ Trước: một hàm vừa kiểm tra, vừa tính tiền, vừa lưu, vừa gửi mail
public void ProcessOrder(Order order)
{
    if (order.Items.Count == 0) throw new Exception("Empty");
    decimal total = 0;
    foreach (var item in order.Items) total += item.Price * item.Quantity;
    if (total > 1_000_000) total *= 0.9m;
    order.Total = total;
    _db.Save(order);
    _mail.Send(order.CustomerEmail, "Đặt hàng thành công");
}

// ✅ Sau: hàm chính đọc như mục lục, mỗi bước là một hàm nhỏ
public void ProcessOrder(Order order)
{
    Validate(order);
    order.Total = CalculateTotal(order);
    _orderRepository.Save(order);
    _notifier.SendConfirmation(order);
}

private decimal CalculateTotal(Order order)
{
    var subtotal = order.Items.Sum(i => i.Price * i.Quantity);
    return ApplyDiscount(subtotal);
}
```

**Gom tham số:**

```csharp
// ❌ Quá nhiều tham số, dễ truyền nhầm thứ tự
CreateUser(string name, string email, string phone, string address, DateTime birthday)

// ✅ Gom thành object
CreateUser(UserInfo info)
```

---

## 4. Comment

**Nguyên tắc:** *"Đừng comment code tệ, hãy viết lại nó."* Code tốt tự giải thích được **cái gì** và **thế nào**; comment chỉ nên giải thích **tại sao**.

| ✅ Comment tốt | ❌ Comment tệ |
|----------------|---------------|
| Giải thích **lý do** một quyết định | Lặp lại điều code đã nói (`i++; // tăng i`) |
| Cảnh báo hậu quả (`// Không gọi song song: API giới hạn 1 request/giây`) | Comment sai, lỗi thời so với code |
| `TODO` có kế hoạch rõ | Code bị comment-out bỏ đó |
| Tài liệu API công khai (`/// <summary>`) | Nhật ký sửa đổi (đã có Git lo) |

**Ví dụ: thay comment bằng tên tốt**

```csharp
// ❌ Trước
// Kiểm tra khách hàng có được giảm giá không
if (customer.Age > 60 && customer.Orders.Count > 10) { ... }

// ✅ Sau: không cần comment nữa
if (customer.IsEligibleForLoyaltyDiscount()) { ... }
```

---

## 5. Xử lý lỗi

**Quy tắc:**

1. **Dùng exception thay vì mã lỗi.** Trả về `-1` hay `null` buộc người gọi phải nhớ kiểm tra; quên là bug.
2. **Không trả về `null`.** Trả về danh sách rỗng, hoặc dùng *Null Object*.
3. **Không truyền `null` vào hàm.**
4. **Không nuốt lỗi** (`catch {}` để trống). Ít nhất phải log hoặc ném lại.
5. **Bắt exception cụ thể**, không bắt `Exception` chung chung nếu không cần.
6. **Fail fast:** kiểm tra đầu vào sai ngay đầu hàm (*guard clause*), đừng để lỗi lan xa.

```csharp
// ❌ Trả về null, nuốt lỗi
public List<Order> GetOrders(int customerId)
{
    try { return _repo.Find(customerId); }
    catch { return null; }   // lỗi biến mất, người gọi dễ gặp NullReferenceException
}

// ✅ Guard clause + không trả null + không nuốt lỗi
public IReadOnlyList<Order> GetOrders(int customerId)
{
    if (customerId <= 0)
        throw new ArgumentOutOfRangeException(nameof(customerId));

    return _repo.Find(customerId) ?? [];
}
```

**Guard clause giúp giảm lồng `if` (arrow code):**

```csharp
// ❌ Lồng nhiều tầng
if (user != null) {
    if (user.IsActive) {
        if (user.HasPermission) { DoWork(); }
    }
}

// ✅ Thoát sớm
if (user is null) return;
if (!user.IsActive) return;
if (!user.HasPermission) return;
DoWork();
```

---

## 6. DRY, KISS, YAGNI

| Nguyên tắc | Ý nghĩa | Vi phạm điển hình |
|------------|---------|-------------------|
| **DRY**: Don't Repeat Yourself | Mỗi tri thức / logic chỉ có **một** chỗ định nghĩa | Copy-paste cùng công thức tính thuế ở 5 nơi; sửa 1 quên 4 |
| **KISS**: Keep It Simple, Stupid | Chọn giải pháp đơn giản nhất chạy được | Dùng 3 design pattern cho bài toán một câu `if` giải được |
| **YAGNI**: You Aren't Gonna Need It | Không viết code cho nhu cầu "có thể sau này cần" | Làm sẵn hỗ trợ 5 loại database khi dự án chỉ dùng 1 |

> **Lưu ý khi làm bài:** DRY không có nghĩa là gộp mọi đoạn code *trông giống nhau*. Hai đoạn giống nhau nhưng thay đổi vì **lý do khác nhau** thì nên để riêng; gộp lại sẽ tạo phụ thuộc sai (liên hệ với nguyên lý **S** trong SOLID).

---

## 7. Code smells & Refactoring

**Code smell:** dấu hiệu trong code cho thấy *có thể* có vấn đề thiết kế. Nó chưa phải bug, nhưng làm code khó sửa.
**Refactoring:** thay đổi cấu trúc code **mà không đổi hành vi**. Cần có unit test để chắc chắn hành vi không đổi.

| Code smell | Dấu hiệu | Cách refactor |
|------------|----------|---------------|
| Long Method | Hàm dài hàng trăm dòng | **Extract Method**: tách thành hàm nhỏ |
| Large Class (God Class) | Class làm mọi thứ | **Extract Class**: tách theo trách nhiệm |
| Long Parameter List | Hàm 5–6 tham số | **Introduce Parameter Object** |
| Duplicated Code | Copy-paste nhiều nơi | Extract Method / dùng chung |
| Magic Number | `if (x > 86400)` | **Replace with Named Constant** (`SecondsPerDay`) |
| Switch/if-else dài theo loại | `switch (type)` lặp ở nhiều nơi | **Replace Conditional with Polymorphism** (dẫn tới Strategy pattern) |
| Feature Envy | Hàm dùng dữ liệu của class khác nhiều hơn của chính nó | **Move Method** sang class đó |
| Dead Code | Code không bao giờ chạy | Xóa (Git vẫn lưu lịch sử) |

**Ví dụ: Replace Conditional with Polymorphism**

```csharp
// ❌ Trước: thêm loại nhân viên mới phải sửa hàm này
decimal CalculateSalary(Employee e)
{
    switch (e.Type)
    {
        case "FullTime": return e.BaseSalary;
        case "PartTime": return e.HoursWorked * e.HourlyRate;
        case "Intern":   return 3_000_000;
        default: throw new ArgumentException();
    }
}

// ✅ Sau: mỗi loại tự biết cách tính lương
abstract class Employee
{
    public abstract decimal CalculateSalary();
}

class FullTimeEmployee : Employee
{
    public decimal BaseSalary { get; init; }
    public override decimal CalculateSalary() => BaseSalary;
}

class PartTimeEmployee : Employee
{
    public decimal HoursWorked { get; init; }
    public decimal HourlyRate { get; init; }
    public override decimal CalculateSalary() => HoursWorked * HourlyRate;
}
```

---

## 8. Clean code trong unit test

Test cũng là code và cũng phải sạch.

**Cấu trúc AAA: Arrange, Act, Assert**

```csharp
[Fact]
public void CalculateSalary_PartTime_ReturnsHoursTimesRate()
{
    // Arrange: chuẩn bị dữ liệu
    var employee = new PartTimeEmployee { HoursWorked = 10, HourlyRate = 50_000 };

    // Act: gọi hàm cần test
    var salary = employee.CalculateSalary();

    // Assert: kiểm tra kết quả
    Assert.Equal(500_000, salary);
}
```

**Nguyên tắc F.I.R.S.T:**

| | Ý nghĩa |
|-|---------|
| **F**ast | Chạy nhanh, để chạy thường xuyên |
| **I**ndependent | Các test không phụ thuộc nhau |
| **R**epeatable | Chạy ở đâu, lúc nào cũng cho cùng kết quả |
| **S**elf-validating | Tự báo pass/fail, không cần người đọc log |
| **T**imely | Viết cùng lúc (hoặc trước) code chính |

**Tên test** nên mô tả: *hàm gì, trong tình huống nào, kết quả mong đợi*, ví dụ `Withdraw_AmountExceedsBalance_ThrowsException`.

---

## 9. Câu hỏi tự luận thường gặp

<details><summary><b>Câu 1.</b> Clean code là gì? Vì sao cần viết clean code?</summary>

- Định nghĩa: code dễ đọc, dễ hiểu, dễ thay đổi.
- Lý do: code được đọc nhiều hơn viết; giảm technical debt; dễ làm việc nhóm, dễ review, ít bug.
- Nêu 3–4 đặc điểm (bảng ở mục 1) + Boy Scout Rule.
</details>

<details><summary><b>Câu 2.</b> Trình bày các nguyên tắc viết hàm. Cho ví dụ.</summary>

- Nhỏ; làm một việc; ít tham số; không side effect; không flag argument; Command–Query Separation.
- Ví dụ: `ProcessOrder` trước/sau ở mục 3.
</details>

<details><summary><b>Câu 3.</b> Khi nào nên và không nên viết comment?</summary>

- Nên: giải thích *tại sao*, cảnh báo, TODO, tài liệu API công khai.
- Không nên: lặp lại code, comment lỗi thời, code comment-out, nhật ký sửa đổi.
- Ví dụ thay comment bằng hàm `IsEligibleForLoyaltyDiscount()`.
</details>

<details><summary><b>Câu 4.</b> Phân biệt DRY, KISS, YAGNI.</summary>

Kẻ bảng như mục 6, mỗi nguyên tắc có ví dụ vi phạm. Thêm ý: DRY không phải gộp mọi đoạn trông giống nhau.
</details>

<details><summary><b>Câu 5.</b> Code smell là gì? Kể tên và cách xử lý.</summary>

- Định nghĩa code smell và refactoring (đổi cấu trúc, không đổi hành vi, cần test).
- Kể 4–5 smell kèm cách refactor (bảng mục 7).
- Một ví dụ code trước/sau (Replace Conditional with Polymorphism).
</details>

<details><summary><b>Câu 6.</b> Cho đoạn code sau, hãy chỉ ra vấn đề và viết lại cho sạch.</summary>

Dạng bài hay gặp nhất. Cách làm:
1. Liệt kê từng vấn đề kèm tên gọi: *tên biến khó hiểu, magic number, hàm làm nhiều việc, nuốt exception, lồng if…*
2. Viết lại code.
3. Giải thích ngắn mỗi thay đổi tuân theo nguyên tắc nào.
</details>

---

## 10. Bài luyện viết tay

Gập tài liệu, viết ra giấy, sau đó mới mở ra so lại.

1. Viết lại hàm sau cho sạch và nêu ít nhất 5 vấn đề:

   ```csharp
   public double calc(List<object[]> d, int t)
   {
       double r = 0;
       try {
           for (int i = 0; i < d.Count; i++) {
               if (t == 1) r += (double)d[i][1] * 0.1;
               else if (t == 2) r += (double)d[i][1] * 0.05;
           }
       } catch { }
       return r;
   }
   ```

2. Viết một unit test theo cấu trúc AAA cho hàm bạn vừa viết lại.
3. Kẻ bảng 5 code smell và cách refactor tương ứng, không nhìn tài liệu.

Tiếp theo: [02 · SOLID](../02-solid/)
