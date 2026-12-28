import threading
from abc import ABC, abstractmethod

# ----- Cách A: Singleton tự viết -----


class GlobalRequestCounter:
    _instance: "GlobalRequestCounter | None" = None
    _creation_lock = threading.Lock()

    _count: int
    _count_lock: threading.Lock

    def __new__(cls) -> "GlobalRequestCounter":
        with cls._creation_lock:
            if cls._instance is None:
                instance = super().__new__(cls)
                instance._count = 0
                instance._count_lock = threading.Lock()
                cls._instance = instance
            return cls._instance

    @property
    def count(self) -> int:
        return self._count

    def increment(self) -> None:
        with self._count_lock:
            self._count += 1


class GlobalReportService:
    """Nhìn __init__ không biết class này dùng bộ đếm, và test khó thay bộ đếm."""

    def create_report(self, title: str) -> str:
        GlobalRequestCounter().increment()
        return f"Báo cáo: {title}"


# ----- Cách B: class thường, nơi khởi động ứng dụng tạo một instance rồi truyền vào -----


class RequestCounter(ABC):
    @property
    @abstractmethod
    def count(self) -> int: ...

    @abstractmethod
    def increment(self) -> None: ...


class InMemoryRequestCounter(RequestCounter):
    def __init__(self) -> None:
        self._count = 0
        self._lock = threading.Lock()

    @property
    def count(self) -> int:
        return self._count

    # Cần lock vì "+=" gồm ba bước đọc, cộng, ghi; hai thread xen vào nhau sẽ mất lượt đếm.
    def increment(self) -> None:
        with self._lock:
            self._count += 1


class ReportService:
    def __init__(self, counter: RequestCounter) -> None:
        self._counter = counter

    def create_report(self, title: str) -> str:
        self._counter.increment()
        return f"Báo cáo: {title}"
