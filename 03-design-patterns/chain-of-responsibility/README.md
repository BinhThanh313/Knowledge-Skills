# Chain of Responsibility

Nhóm: Behavioral. Ý định: chuyển request qua chuỗi handler; mỗi handler tự xử lý hoặc chuyển tiếp, người gửi không cần biết ai xử lý.

| Output | Nội dung |
| --- | --- |
| [1-example](1-example/) | Ví dụ thực tế bằng hình ảnh, code sample, cách dùng unit test |
| [2-python](2-python/) | Ví dụ thực tế trong Python |
| [3-exercise](3-exercise/) | Bài tập nâng cao: đề bài, lời giải, unit test |

## Ưu / nhược

| Ưu | Nhược |
| --- | --- |
| Tách người gửi và người xử lý; dễ thêm/đổi thứ tự | Request có thể không ai xử lý |
| Mỗi handler một trách nhiệm (SRP) | Khó debug chuỗi dài; lắp sai thứ tự cho kết quả sai |

Không dùng khi: chỉ có 1–2 nhánh xử lý cố định hoặc thứ tự luôn bất biến.
