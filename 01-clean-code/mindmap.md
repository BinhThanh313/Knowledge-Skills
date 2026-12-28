# Clean Code

## Đặt tên
- Thể hiện ý định
  - `elapsed_days`, không phải `d`
- Class danh từ, hàm động từ
  - `OrderProcessor`, `calculate_total()`
- Bool dạng câu hỏi
  - `is_active`, `has_permission`
- Không magic number
  - `OrderStatus.SHIPPED`, không phải `3`

## Hàm
- Nhỏ, làm một việc
  - Dưới ~20 dòng; mô tả cần chữ "và" thì tách
- 0-2 tham số
  - Trên 3 thì gom thành object
- Không side effect
  - Không âm thầm đổi thứ mà tên hàm không nói
- Không flag argument
  - Tham số bool rẽ nhánh: tách thành 2 hàm
- Command-Query Separation
  - Hoặc đổi trạng thái, hoặc trả dữ liệu

## Comment
- Giải thích tại sao
  - Code đã nói cái gì và thế nào
- Không lặp lại code
  - Tránh `i += 1  # tăng i`
- Không để code comment-out
  - Xóa đi, Git đã lưu lịch sử

## Xử lý lỗi
- Exception thay mã lỗi
  - `raise`, không `return -1`
- Không trả None
  - Trả danh sách rỗng hoặc Null Object
- Không nuốt lỗi
  - Tránh `except: pass`
- Guard clause
  - Kiểm tra sai đầu hàm, thoát sớm, đỡ lồng `if`

## Nguyên tắc
- DRY
  - Don't Repeat Yourself: mỗi logic chỉ ở một chỗ
- KISS
  - Keep It Simple, Stupid: chọn cách đơn giản nhất
- YAGNI
  - You Aren't Gonna Need It: chưa cần thì chưa làm
- Boy Scout Rule
  - Sửa chỗ nào, để chỗ đó sạch hơn

## Code smell
- Long Method
  - Hàm quá dài → Extract Method
- God Class
  - Class ôm mọi việc → Extract Class
- Magic Number
  - Số không rõ nghĩa → Named Constant
- Switch theo loại
  - `if`/`match` theo loại lặp nhiều nơi → Polymorphism
- Feature Envy
  - Hàm dùng dữ liệu class khác là chính → Move Method

## Unit test
- AAA
  - Arrange: chuẩn bị dữ liệu
  - Act: gọi hàm cần test
  - Assert: kiểm tra kết quả
- F.I.R.S.T
  - Fast: chạy nhanh
  - Independent: không phụ thuộc test khác
  - Repeatable: chạy lại vẫn cùng kết quả
  - Self-validating: tự báo pass/fail
  - Timely: viết cùng hoặc trước code chính
- Tên test mô tả tình huống
  - `test_hàm_tình_huống_kết_quả`
