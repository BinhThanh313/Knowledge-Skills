# Design Patterns

**Design pattern**: giải pháp đã kiểm chứng cho vấn đề thiết kế lặp lại (không phải code copy). Nhóm Gang of Four (1994) chia 23 pattern thành 3 loại: Creational (khởi tạo), Structural (cấu trúc), Behavioral (hành vi).

Mỗi pattern một thư mục, bên trong có 3 output:

| Thư mục | Nội dung |
| --- | --- |
| `<pattern>/1-example/` | Ví dụ thực tế bằng hình ảnh, code sample, cách dùng unit test |
| `<pattern>/2-python/` | Ví dụ thực tế trong Python |
| `<pattern>/3-exercise/` | Bài tập nâng cao: đề bài, lời giải, unit test |

Sơ đồ tư duy ở [mindmap/](mindmap/) ([bản chữ](mindmap/mindmap.md), [ảnh](<mindmap/design patterns.png>)).

Mới học hoặc cần ôn nhanh: [on-thi.md](on-thi.md) (dịch từng từ, code ngắn, bài tập có lời giải).

Cần Python 3.12 trở lên. Cài pytest: `python -m pip install -r requirements.txt`. Chạy toàn bộ test từ thư mục này: `python -m pytest`. Chạy riêng một pattern: `python -m pytest strategy`.

Quy ước trong code: interface viết bằng `ABC` + `@abstractmethod`, object chỉ chứa dữ liệu viết bằng `@dataclass(frozen=True)`, tên bắt đầu bằng `_` là phần nội bộ.

## Danh sách pattern

| Nhóm | Pattern | Ý định | Đời thực | Trong Python |
| --- | --- | --- | --- | --- |
| Behavioral | [Strategy](strategy/) | Đóng gói thuật toán để đổi lúc chạy | Google Maps chọn ô tô/xe máy | `sorted(key=...)`, `json.dumps(default=...)` |
| Behavioral | [Observer](observer/) | Đổi trạng thái tự báo cho nhiều object | Đăng ký kênh YouTube | `logging.Handler`, `Future.add_done_callback` |
| Behavioral | [Chain of Responsibility](chain-of-responsibility/) | Chuyển request qua chuỗi handler | Tổng đài chuyển cấp | Middleware của Django, FastAPI |
| Behavioral | [Template Method](template-method/) | Lớp cha giữ khung, lớp con điền bước | Công thức pha đồ uống | `threading.Thread`, `json.JSONEncoder` |
| Creational | [Factory Method](factory-method/) | Giao việc tạo object cho lớp con/hàm riêng | Gọi món theo tên | `__iter__`, `Logger.makeRecord` |
| Creational | [Builder](builder/) | Tạo object phức tạp từng bước | Gọi bánh mì chọn từng lớp | `ArgumentParser`, `EmailMessage` |
| Creational | [Singleton](singleton/) | Đảm bảo một class chỉ có một instance | Một quốc gia một chính phủ | Module, `functools.cache` |
| Structural | [Adapter](adapter/) | Đổi interface này sang interface client cần | Cục chuyển ổ cắm | `io.TextIOWrapper`, `cmp_to_key` |
| Structural | [Decorator](decorator/) | Bọc object để thêm hành vi | Cà phê thêm sữa, kem | `GzipFile`, `BufferedWriter` |
| Structural | [Facade](facade/) | Interface đơn giản cho hệ thống con | Nút "Xem phim" trên remote | `requests.get`, `Path.read_text` |

## Cặp dễ nhầm

| Cặp | Khác nhau |
| --- | --- |
| Strategy vs Template Method | Strategy dùng composition (đổi lúc chạy); Template Method dùng kế thừa (cố định khi viết class) |
| Decorator vs Adapter | Decorator giữ nguyên interface, thêm hành vi; Adapter đổi interface |
| Adapter vs Facade | Adapter làm khớp một class; Facade đơn giản hóa cả hệ thống con |
| Decorator vs Chain of Responsibility | Decorator chạy hết các lớp bọc; Chain có thể dừng chuỗi |
| Factory Method vs Builder | Factory tạo một bước (chọn loại); Builder tạo một object nhiều bước |

Trình bày một pattern: tên + nhóm, vấn đề, ví dụ đời thực, sơ đồ class, code khung, unit test AAA, ví dụ Python, ưu/nhược và khi nào không dùng.
