# Strategy

Nhóm: Behavioral. Ý định: đóng gói các thuật toán trong một họ để thay thế lẫn nhau lúc chạy.

| Output | Nội dung |
| --- | --- |
| [example](example/) | Ví dụ thực tế bằng hình ảnh, code sample, cách dùng unit test |
| [stdlib](stdlib/) | Ví dụ thực tế trong Python |
| [exercise](exercise/) | Bài tập nâng cao: đề bài, lời giải, unit test |

## Ưu / nhược

| Ưu | Nhược |
| --- | --- |
| Thêm thuật toán không sửa code cũ (OCP) | Sinh thêm nhiều class nhỏ |
| Đổi thuật toán lúc chạy, test độc lập | Client phải biết chọn strategy nào |

Không dùng khi: chỉ có 2 nhánh cố định hoặc strategy chỉ là một hàm không trạng thái (truyền thẳng một hàm).
