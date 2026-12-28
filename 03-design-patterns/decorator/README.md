# Decorator

Nhóm: Structural. Ý định: gắn thêm hành vi cho object lúc chạy bằng cách bọc nó trong object cùng interface.

| Output | Nội dung |
| --- | --- |
| [1-example](1-example/) | Ví dụ thực tế bằng hình ảnh, code sample, cách dùng unit test |
| [2-python](2-python/) | Ví dụ thực tế trong Python |
| [3-exercise](3-exercise/) | Bài tập nâng cao: đề bài, lời giải, unit test |

## Ưu / nhược

| Ưu | Nhược |
| --- | --- |
| Thêm hành vi không sửa class gốc (OCP), mỗi lớp 1 trách nhiệm (SRP) | Nhiều object nhỏ, khó debug |
| Kết hợp linh hoạt lúc chạy, tránh bùng nổ lớp con | Thứ tự bọc ảnh hưởng kết quả; interface lớn phải forward nhiều hàm |

Không dùng khi: chỉ cần một biến thể hành vi cố định hoặc cần đổi interface (dùng Adapter).
Dễ nhầm: Adapter đổi interface; Proxy kiểm soát truy cập; Chain có thể dừng chuỗi còn Decorator thường luôn gọi `inner`.
