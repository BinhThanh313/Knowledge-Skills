# Singleton: ví dụ thực tế

## Vấn đề

Tài nguyên dùng chung (cấu hình, cache, pool) tạo nhiều bản sẽ tốn tài nguyên và lệch dữ liệu. Ví dụ đời thực: một quốc gia chỉ có một chính phủ chính thức.

```python
# Ngây thơ: không an toàn đa luồng (2 thread cùng thấy None sẽ tạo 2 instance)
class AppConfig:
    _instance = None

    def __new__(cls):
        if cls._instance is None:
            cls._instance = super().__new__(cls)
        return cls._instance
```

![Một chính phủ cho mọi công dân và một AppConfig cho mọi thread](singleton.svg)

| Vai trò | Đời thực | Trong code |
| --- | --- | --- |
| Singleton | Chính phủ | `AppConfig` |
| Điểm truy cập | Cổng dịch vụ công | `AppConfig()` |
| Client | Công dân, doanh nghiệp | Mọi thread, mọi class |

## Sơ đồ

```mermaid
classDiagram
    class AppConfig {
        -AppConfig _instance$
        -Lock _lock$
        +__new__() AppConfig$
    }
    AppConfig --> AppConfig : _instance
```

Mẫu GoF cần ba yếu tố: chặn tạo object từ bên ngoài, một biến của class giữ instance, một điểm truy cập chung. Python không có constructor `private`, nên ta override `__new__` để `AppConfig()` luôn trả về cùng một object.

## Code

```python
class Settings:
    """Class bình thường, không tự lo chuyện chỉ có một instance."""

    def __init__(self) -> None:
        self.loaded_at = datetime.now(UTC)


# Cách 1 (khuyên dùng): biến ở cấp module
settings = Settings()


# Cách 2: đúng mẫu GoF, double-checked locking
class AppConfig:
    """Cách 2: đúng mẫu GoF, tạo lười và an toàn đa luồng nhờ double-checked locking."""

    _instance: "AppConfig | None" = None
    _lock = threading.Lock()

    loaded_at: datetime

    # Khởi tạo ở đây thay vì __init__, vì __init__ chạy lại mỗi lần gọi AppConfig().
    def __new__(cls) -> "AppConfig":
        if cls._instance is None:
            with cls._lock:
                if cls._instance is None:
                    instance = super().__new__(cls)
                    instance.loaded_at = datetime.now(UTC)
                    cls._instance = instance  # gán sau cùng, khi object đã đủ dữ liệu
        return cls._instance
```

Cách 1 đủ dùng vì Python chỉ chạy nội dung module một lần, kể cả khi nhiều thread cùng import. Khác với cách 2, object được tạo ngay lúc import chứ không đợi tới lần dùng đầu tiên.

`@functools.cache` trên một hàm tạo cũng cho kết quả tương tự, nhưng nếu nhiều thread cùng gọi lần đầu thì hàm có thể chạy hơn một lần.

Code chạy được: [`app_config.py`](app_config.py)

## Unit test

Gọi `AppConfig()` từ nhiều thread cùng lúc và kiểm tra tất cả nhận cùng một object.

```python
def test_app_config_many_threads_is_same_object(monkeypatch):
    # Xóa instance cũ để các thread tranh nhau tạo lần đầu.
    monkeypatch.setattr(AppConfig, "_instance", None)

    with ThreadPoolExecutor(max_workers=16) as pool:
        instances = list(pool.map(lambda _: AppConfig(), range(TASK_COUNT)))

    assert all(instance is AppConfig() for instance in instances)
```

Test đầy đủ: [`test_app_config.py`](../../../tests/singleton/test_app_config.py). Chạy riêng phần này (từ thư mục `03-design-patterns`):

```bash
python -m pytest tests/singleton
```
