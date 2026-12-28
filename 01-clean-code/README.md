# Clean Code

**Clean Code**: code dễ đọc, dễ hiểu, dễ sửa. Code được đọc nhiều hơn viết (khoảng 10:1), code bẩn tạo nợ kỹ thuật (technical debt) và dễ sinh bug.

Boy Scout Rule: sửa chỗ nào thì để nó sạch hơn lúc đầu.

## Đặt tên
- Thể hiện ý định (`elapsed_days`, không phải `d`), tránh viết tắt (`customer_address`, không phải `cust_addr`), không dùng magic number (`OrderStatus.SHIPPED`, không phải `3`).
- Class là danh từ (`OrderProcessor`), hàm là động từ (`calculate_total`), bool dạng câu hỏi (`is_active`, `has_permission`), nhất quán từ vựng (chỉ dùng `get`, không trộn `fetch`/`retrieve`).
- Quy ước Python (PEP 8): `PascalCase` (class), `snake_case` (hàm, biến, tham số, module), `UPPER_CASE` (hằng số), `_snake_case` (phần nội bộ của class hoặc module).

```python
# Trước
def get(l):
    return [x for x in l if x[0] == 4]


# Sau
def get_flagged_cells(board: list[Cell]) -> list[Cell]:
    return [cell for cell in board if cell.is_flagged]
```

## Hàm
- Nhỏ (dưới ~20 dòng) và chỉ làm một việc (mô tả cần chữ "và" là đang làm nhiều việc).
- 0–2 tham số; trên 3 thì gom thành object (`create_user(info: UserInfo)`).
- Không side effect ẩn, không flag argument (tách `render_for_print()` và `render_for_screen()`).
- Command–Query Separation: hàm hoặc đổi trạng thái, hoặc trả dữ liệu, không làm cả hai.

```python
# Trước: kiểm tra, tính tiền, lưu DB, gửi mail chung một hàm
# Sau: mỗi bước một hàm nhỏ
def process_order(self, order: Order) -> None:
    self._validate(order)
    order.total = self._calculate_total(order)
    self._order_repo.save(order)
    self._notifier.send_confirmation(order)
```

## Comment
Code tự nói cái gì và thế nào; comment chỉ giải thích tại sao.
- Nên: lý do quyết định, cảnh báo (`# API giới hạn 1 req/s`), TODO có kế hoạch, docstring `"""..."""` cho API công khai.
- Không nên: lặp lại code (`i += 1  # tăng i`), comment lỗi thời, code bị comment-out, nhật ký sửa đổi (dùng Git).

```python
# Trước: kiểm tra giảm giá
if customer.age > 60 and len(customer.orders) > 10: ...
# Sau
if customer.is_eligible_for_loyalty_discount(): ...
```

## Xử lý lỗi
- Dùng exception thay mã lỗi (`-1`), bắt exception cụ thể, không nuốt lỗi (`except: pass`).
- Không truyền hoặc trả `None` (trả danh sách rỗng `[]` hoặc Null Object).
- Fail fast bằng guard clause để tránh lồng nhiều `if`.

```python
# Trước: trả None và nuốt lỗi
try:
    return self._repo.find(order_id)
except Exception:
    return None

# Sau
if order_id <= 0:
    raise ValueError("order_id phải lớn hơn 0")
return self._repo.find(order_id) or []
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
| Magic Number | `x > 86400` | Replace with Named Constant (`SECONDS_PER_DAY`) |
| Switch theo loại lặp lại | `if`/`match` theo loại ở nhiều nơi | Replace Conditional with Polymorphism |
| Feature Envy | Dùng dữ liệu class khác là chính | Move Method |
| Dead Code | Không bao giờ chạy | Xóa |

## Unit test
Cấu trúc AAA: Arrange (chuẩn bị), Act (gọi hàm), Assert (kiểm tra).
Tên test: `test_hàm_tình_huống_kết_quả`, ví dụ `test_withdraw_amount_exceeds_balance_raises`.
**F.I.R.S.T**: Fast (nhanh), Independent (độc lập), Repeatable (kết quả ổn định), Self-validating (tự báo pass/fail), Timely (viết cùng hoặc trước code chính).

```python
def test_calculate_salary_part_time_returns_hours_times_rate():
    employee = PartTimeEmployee(hours_worked=10, hourly_rate=50_000)  # Arrange
    salary = employee.calculate_salary()                              # Act
    assert salary == 500_000                                          # Assert
```

## Câu hỏi hay ra
1. Clean code là gì, vì sao cần?
   - Dễ đọc, dễ hiểu, dễ sửa; đọc nhiều hơn viết (10:1), giảm technical debt, dễ làm việc nhóm.
   - Nêu Boy Scout Rule.
2. Các nguyên tắc viết hàm?
   - Nhỏ, một việc, ít tham số, không side effect, không flag argument, Command–Query Separation.
   - Kèm ví dụ tách `process_order`.
3. Khi nào nên và không nên viết comment?
   - Nên giải thích tại sao, cảnh báo, TODO, docstring; tránh lặp code, lỗi thời, comment-out, nhật ký.
4. Phân biệt DRY, KISS, YAGNI?
   - Kẻ bảng định nghĩa và ví dụ vi phạm; thêm ý DRY không gộp hai logic khác lý do đổi.
5. Code smell là gì? Nêu cách refactor.
   - Phân biệt smell và refactoring; nêu 4–5 smell trong bảng (Long Method, God Class, Magic Number, Switch, Feature Envy).
