# Observer

Nhóm: Behavioral. Ý định: khi Subject đổi trạng thái, tự động báo cho mọi Observer đang đăng ký (quan hệ 1–nhiều).

| Output | Nội dung |
| --- | --- |
| [1-example](1-example/) | Ví dụ thực tế bằng hình ảnh, code sample, cách dùng unit test |
| [2-python](2-python/) | Ví dụ thực tế trong Python |
| [3-exercise](3-exercise/) | Bài tập nâng cao: đề bài, lời giải, unit test |

## Ưu / nhược

| Ưu | Nhược |
| --- | --- |
| Subject và observer liên kết lỏng; thêm observer không sửa subject (OCP) | Thứ tự thông báo không đảm bảo |
| Đăng ký/hủy lúc chạy; nền tảng của event-driven/pub-sub | Quên hủy dễ memory leak; khó debug chuỗi dài |

Không dùng khi: cần thứ tự thực thi nghiêm ngặt hoặc chỉ có đúng một bên nhận cố định.
