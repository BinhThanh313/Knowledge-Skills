# Facade

Nhóm: Structural. Ý định: cung cấp một interface đơn giản cho hệ thống con phức tạp gồm nhiều class.

| Output | Nội dung |
| --- | --- |
| [example](example/) | Ví dụ thực tế bằng hình ảnh, code sample, cách dùng unit test |
| [stdlib](stdlib/) | Ví dụ thực tế trong Python |
| [exercise](exercise/) | Bài tập nâng cao: đề bài, lời giải, unit test |

## Ưu / nhược

| Ưu | Nhược |
| --- | --- |
| Client gọn, ít phụ thuộc; che giấu độ phức tạp | Dễ thành God Object nếu ôm quá nhiều việc |
| Đổi bên trong không ảnh hưởng client; vẫn gọi lẻ được | Thêm một lớp trung gian |

Không dùng khi: chỉ bọc một class duy nhất mà không đơn giản hóa gì.
Dễ nhầm: Adapter làm khớp một interface có sẵn; Facade tạo interface mới đơn giản hơn cho nhiều class. Mediator điều phối giao tiếp hai chiều; Facade là cửa vào một chiều.
