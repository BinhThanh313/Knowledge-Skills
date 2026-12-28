# Adapter

Nhóm: Structural. Ý định: chuyển interface của một class sang interface khác mà client cần để các class không tương thích làm việc cùng nhau.

| Output | Nội dung |
| --- | --- |
| [example](example/) | Ví dụ thực tế bằng hình ảnh, code sample, cách dùng unit test |
| [stdlib](stdlib/) | Ví dụ thực tế trong Python |
| [exercise](exercise/) | Bài tập nâng cao: đề bài, lời giải, unit test |

## Ưu / nhược

| Ưu | Nhược |
| --- | --- |
| Dùng lại code cũ không cần sửa; tách logic chuyển đổi (SRP) | Thêm một lớp trung gian |
| Đổi nhà cung cấp chỉ viết adapter mới (OCP) | Thừa nếu sửa được code gốc |

Không dùng khi: kiểm soát được và sửa trực tiếp được class gốc. Trong Clean Architecture, tầng Infrastructure chứa các adapter (Ports & Adapters).
