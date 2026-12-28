# Builder

Nhóm: Creational. Ý định: tách việc tạo object phức tạp thành nhiều bước để cùng quy trình tạo được nhiều cấu hình khác nhau.

| Output | Nội dung |
| --- | --- |
| [example](example/) | Ví dụ thực tế bằng hình ảnh, code sample, cách dùng unit test |
| [stdlib](stdlib/) | Ví dụ thực tế trong Python |
| [exercise](exercise/) | Bài tập nâng cao: đề bài, lời giải, unit test |

## Ưu / nhược

| Ưu | Nhược |
| --- | --- |
| Dễ đọc, kiểm tra hợp lệ tập trung ở `build()` | Thêm class builder |
| Kết quả có thể bất biến (immutable) | Thừa với object ít thuộc tính (Python đã có tham số mặc định và truyền theo tên) |

Không dùng khi: object đơn giản không có quy tắc validate hoặc bước khởi tạo phức tạp.
