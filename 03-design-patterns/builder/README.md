# Builder

Nhóm: Creational. Ý định: tách việc tạo object phức tạp thành nhiều bước để cùng quy trình tạo được nhiều cấu hình khác nhau.

| Output | Nội dung |
| --- | --- |
| [1-example](1-example/) | Ví dụ thực tế bằng hình ảnh, code sample, cách dùng unit test |
| [2-dotnet](2-dotnet/) | Ví dụ thực tế trong .NET |
| [3-exercise](3-exercise/) | Bài tập nâng cao: đề bài, lời giải, unit test |

## Ưu / nhược

| Ưu | Nhược |
| --- | --- |
| Dễ đọc, kiểm tra hợp lệ tập trung ở `Build()` | Thêm class builder |
| Kết quả có thể bất biến (immutable) | Thừa với object ít thuộc tính |

Không dùng khi: object đơn giản không có quy tắc validate hoặc bước khởi tạo phức tạp.
