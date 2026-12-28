# Singleton: bài tập nâng cao

So sánh bộ đếm request toàn cục theo hai cách: (A) Singleton tự viết bằng `__new__`, (B) `RequestCounter` tạo một lần rồi truyền vào `__init__`.
- `increment()` phải thread-safe (dùng `threading.Lock`, vì `+=` không phải một bước duy nhất).
- Test 1.000 task gọi song song ra `count == 1000`.
- Viết test cho `ReportService` dùng cả hai cách và kết luận vì sao nên chọn cách B.

<details>
<summary>Lời giải</summary>

- Code: [`request_counters.py`](request_counters.py)
- Test: [`test_request_counters.py`](../../../tests/singleton/test_request_counters.py)

```python
# Cách A: dependency bị giấu bên trong
class GlobalReportService:
    def create_report(self, title: str) -> str:
        GlobalRequestCounter().increment()
        return f"Báo cáo: {title}"


# Cách B: dependency lộ rõ ở __init__
class ReportService:
    def __init__(self, counter: RequestCounter) -> None:
        self._counter = counter

    def create_report(self, title: str) -> str:
        self._counter.increment()
        return f"Báo cáo: {title}"
```

Kết luận: chọn cách B.

| | A: `__new__` | B: truyền vào `__init__` |
| --- | --- | --- |
| Dependency | Ẩn trong thân hàm | Thấy ngay ở `__init__` (DIP) |
| Thay bằng fake khi test | Phải vá bằng `monkeypatch` | Được (`FakeCounter`) |
| Trạng thái giữa các test | Dùng chung, phải so với số đếm trước đó | Mỗi test một bộ đếm mới |
| Đảm bảo một instance | Class tự lo | Nơi khởi động ứng dụng lo, class chỉ lo việc đếm (SRP) |

Vì trạng thái dùng chung, test của cách A không thể đòi `count == 1000` mà phải so `before + 1000`, và các test đụng tới bộ đếm không được chạy song song trong cùng một tiến trình.

</details>
