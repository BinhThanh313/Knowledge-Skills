# Design Patterns

**Design pattern**: giải pháp đã kiểm chứng cho vấn đề thiết kế lặp lại (không phải code copy). Nhóm Gang of Four (1994) chia 23 pattern thành 3 loại: Creational (khởi tạo), Structural (cấu trúc), Behavioral (hành vi).

```text
03-design-patterns/
├── design_patterns/       # package Python, mỗi pattern một thư mục
│   └── strategy/
│       ├── example/       # ví dụ thực tế bằng hình ảnh, code sample, cách dùng unit test
│       ├── stdlib/        # ví dụ có sẵn trong Python
│       └── exercise/      # bài tập nâng cao: đề bài, lời giải, unit test
├── frameworks/            # thử pattern với framework thật (FastAPI...)
├── tests/                 # unit test, chia thư mục giống design_patterns
└── pyproject.toml         # phiên bản Python, thư viện cần cài, cấu hình pytest
```

Học xong pattern thì thử đưa vào framework: [frameworks/](frameworks/).

Sơ đồ tư duy ở [mindmap/](mindmap/) ([bản chữ](mindmap/mindmap.md), [ảnh](<mindmap/design patterns.png>)).

Mới học hoặc cần ôn nhanh: [on-thi.md](on-thi.md) (dịch từng từ, code ngắn, bài tập có lời giải).

Cần Python 3.12 trở lên. Từ thư mục này, cài đặt: `python -m pip install -e ".[dev]"`. Chạy toàn bộ test: `python -m pytest`. Chạy riêng một pattern: `python -m pytest tests/strategy`.

Import từ bất kỳ đâu trong dự án: `from design_patterns.strategy.example.shipping import Checkout`.

Quy ước trong code: interface viết bằng `ABC` + `@abstractmethod`, object chỉ chứa dữ liệu viết bằng `@dataclass(frozen=True)`, tên bắt đầu bằng `_` là phần nội bộ.

## Danh sách pattern

| Nhóm | Pattern | Ý định | Đời thực | Trong Python |
| --- | --- | --- | --- | --- |
| Behavioral | [Strategy](design_patterns/strategy/) | Đóng gói thuật toán để đổi lúc chạy | Google Maps chọn ô tô/xe máy | `sorted(key=...)`, `json.dumps(default=...)` |
| Behavioral | [Observer](design_patterns/observer/) | Đổi trạng thái tự báo cho nhiều object | Đăng ký kênh YouTube | `logging.Handler`, `Future.add_done_callback` |
| Behavioral | [Chain of Responsibility](design_patterns/chain_of_responsibility/) | Chuyển request qua chuỗi handler | Tổng đài chuyển cấp | Middleware của Django, FastAPI |
| Behavioral | [Template Method](design_patterns/template_method/) | Lớp cha giữ khung, lớp con điền bước | Công thức pha đồ uống | `threading.Thread`, `json.JSONEncoder` |
| Creational | [Factory Method](design_patterns/factory_method/) | Giao việc tạo object cho lớp con/hàm riêng | Gọi món theo tên | `__iter__`, `Logger.makeRecord` |
| Creational | [Builder](design_patterns/builder/) | Tạo object phức tạp từng bước | Gọi bánh mì chọn từng lớp | `ArgumentParser`, `EmailMessage` |
| Creational | [Singleton](design_patterns/singleton/) | Đảm bảo một class chỉ có một instance | Một quốc gia một chính phủ | Module, `functools.cache` |
| Structural | [Adapter](design_patterns/adapter/) | Đổi interface này sang interface client cần | Cục chuyển ổ cắm | `io.TextIOWrapper`, `cmp_to_key` |
| Structural | [Decorator](design_patterns/decorator/) | Bọc object để thêm hành vi | Cà phê thêm sữa, kem | `GzipFile`, `BufferedWriter` |
| Structural | [Facade](design_patterns/facade/) | Interface đơn giản cho hệ thống con | Nút "Xem phim" trên remote | `requests.get`, `Path.read_text` |

## Cặp dễ nhầm

| Cặp | Khác nhau |
| --- | --- |
| Strategy vs Template Method | Strategy dùng composition (đổi lúc chạy); Template Method dùng kế thừa (cố định khi viết class) |
| Decorator vs Adapter | Decorator giữ nguyên interface, thêm hành vi; Adapter đổi interface |
| Adapter vs Facade | Adapter làm khớp một class; Facade đơn giản hóa cả hệ thống con |
| Decorator vs Chain of Responsibility | Decorator chạy hết các lớp bọc; Chain có thể dừng chuỗi |
| Factory Method vs Builder | Factory tạo một bước (chọn loại); Builder tạo một object nhiều bước |

Trình bày một pattern: tên + nhóm, vấn đề, ví dụ đời thực, sơ đồ class, code khung, unit test AAA, ví dụ Python, ưu/nhược và khi nào không dùng.
