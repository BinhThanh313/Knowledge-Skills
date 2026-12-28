# Singleton

Nhóm: Creational. Ý định: đảm bảo một class chỉ có một instance và cung cấp điểm truy cập toàn cục.

| Output | Nội dung |
| --- | --- |
| [1-example](1-example/) | Ví dụ thực tế bằng hình ảnh, code sample, cách dùng unit test |
| [2-python](2-python/) | Ví dụ thực tế trong Python |
| [3-exercise](3-exercise/) | Bài tập nâng cao: đề bài, lời giải, unit test |

## Ưu / nhược

| Ưu | Nhược |
| --- | --- |
| Đảm bảo duy nhất một instance, khởi tạo lười | Trạng thái toàn cục: khó test (vi phạm Independent), ẩn dependency (DIP) |
| Truy cập tiện | Vi phạm SRP; phải xử lý đa luồng |

Không dùng khi: có thể tạo object một lần lúc khởi động rồi truyền vào nơi cần, hoặc dùng biến ở cấp module. Tự viết Singleton dễ thành anti-pattern.
