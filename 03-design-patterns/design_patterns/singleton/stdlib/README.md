# Singleton trong Python

- `None`, `True`, `False` là singleton, nên so sánh bằng `is None`.
- Module: `import json` ở đâu cũng ra cùng một object. `logging.getLogger("shop")` cũng vậy.
- `@functools.cache` trên hàm tạo object, hay dùng cho `get_settings()` trong FastAPI.

Ba kiểu vòng đời hay gặp trong ứng dụng web, ví dụ với `Depends` của FastAPI:

| Vòng đời | Cách viết | Cùng request | Khác request |
| --- | --- | --- | --- |
| Singleton (cấu hình, connection pool) | Hàm có `@cache` | cùng object | cùng object |
| Scoped (kết nối, `Session`) | `Depends(get_db)` | cùng object | khác object |
| Transient | `Depends(get_x, use_cache=False)` | khác object | khác object |

Captive dependency: Singleton giữ một object Scoped. Python không có container kiểm tra lỗi này, nên nó chỉ lộ ra ở request thứ hai:

```python
def test_captive_dependency_singleton_holds_closed_connection():
    @cache
    def get_report_service() -> ReportService:
        return ReportService(connection)

    # Request 1: service sống mãi, nhưng kết nối chỉ sống trong request này.
    with closing(sqlite3.connect(":memory:")) as connection:
        assert get_report_service().count() == 1

    # Request 2: service vẫn giữ kết nối cũ đã đóng.
    with closing(sqlite3.connect(":memory:")) as connection:
        with pytest.raises(sqlite3.ProgrammingError):
            get_report_service().count()
```

Cách sửa: service cũng tạo theo từng request, hoặc nhận kết nối qua tham số của hàm.

Test cho các ví dụ dùng thư viện chuẩn: [`test_stdlib.py`](../../../tests/singleton/test_stdlib.py)
