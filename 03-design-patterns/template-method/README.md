# Template Method

Nhóm: Behavioral. Ý định: lớp cha định nghĩa khung thuật toán, lớp con override một số bước mà không đổi thứ tự tổng thể.

| Output | Nội dung |
| --- | --- |
| [1-example](1-example/) | Ví dụ thực tế bằng hình ảnh, code sample, cách dùng unit test |
| [2-python](2-python/) | Ví dụ thực tế trong Python |
| [3-exercise](3-exercise/) | Bài tập nâng cao: đề bài, lời giải, unit test |

## Ưu / nhược

| Ưu | Nhược |
| --- | --- |
| Gom phần chung (DRY), kiểm soát thứ tự bước | Gắn chặt với lớp cha (kế thừa), khó đổi lúc chạy |
| Lớp con chỉ viết phần khác biệt | Nhiều bước khiến khó theo dõi override |

Không dùng khi: cần đổi toàn bộ thuật toán lúc chạy (dùng Strategy — composition). Hollywood Principle: "Don't call us, we'll call you" (lớp cha gọi lớp con).
