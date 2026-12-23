# Singleton

Nhóm: Creational. Ý định: đảm bảo một class chỉ có một instance và cung cấp điểm truy cập toàn cục.

| Output | Nội dung |
| --- | --- |
| [1-example](1-example/) | Ví dụ thực tế bằng hình ảnh, code sample, cách dùng unit test |
| [2-dotnet](2-dotnet/) | Ví dụ thực tế trong .NET |
| [3-exercise](3-exercise/) | Bài tập nâng cao: đề bài, lời giải, unit test |

## Ưu / nhược

| Ưu | Nhược |
| --- | --- |
| Đảm bảo duy nhất một instance, khởi tạo lười | Trạng thái toàn cục: khó test (vi phạm Independent), ẩn dependency (DIP) |
| Truy cập tiện | Vi phạm SRP; phải xử lý đa luồng |

Không dùng khi: có thể dùng DI container (`AddSingleton`). Tự viết Singleton dễ thành anti-pattern.
