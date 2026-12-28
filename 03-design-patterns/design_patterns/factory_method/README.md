# Factory Method

Nhóm: Creational. Ý định: định nghĩa phương thức tạo object nhưng để lớp con (hoặc hàm riêng) quyết định tạo class cụ thể nào; client chỉ dùng interface.

| Output | Nội dung |
| --- | --- |
| [example](example/) | Ví dụ thực tế bằng hình ảnh, code sample, cách dùng unit test |
| [stdlib](stdlib/) | Ví dụ thực tế trong Python |
| [exercise](exercise/) | Bài tập nâng cao: đề bài, lời giải, unit test |

## Ưu / nhược

| Ưu | Nhược |
| --- | --- |
| Tách client khỏi class cụ thể (DIP); gom logic tạo (SRP) | Sinh thêm nhiều class/lớp con |
| Dễ mở rộng loại mới, dễ thay bản giả khi test | Thừa nếu chỉ có một loại object |

Không dùng khi: chỉ có đúng một implementation và không có nhu cầu thay thế.
