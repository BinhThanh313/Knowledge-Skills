import threading
from datetime import UTC, datetime


class Settings:
    """Class bình thường, không tự lo chuyện chỉ có một instance."""

    def __init__(self) -> None:
        self.loaded_at = datetime.now(UTC)


# Cách 1 (khuyên dùng): biến ở cấp module. Python chỉ chạy nội dung module một lần, kể cả khi
# nhiều thread cùng import, nên mọi nơi "from app_config import settings" nhận cùng một object.
settings = Settings()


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
