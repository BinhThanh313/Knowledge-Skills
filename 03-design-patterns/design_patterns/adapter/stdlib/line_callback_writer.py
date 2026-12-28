import io
from collections.abc import Callable


class LineCallbackWriter(io.TextIOBase):
    """Adapter tự viết cho một kiểu của thư viện chuẩn.

    Code chỉ biết ghi ra file dạng chữ (ví dụ print) nay ghi được vào một hàm nhận từng dòng
    (logger.info, list.append...). Dòng cuối chưa có "\\n" được đẩy ra khi flush hoặc close.
    """

    def __init__(self, write_line: Callable[[str], object]) -> None:
        self._write_line = write_line
        self._pending = ""

    def writable(self) -> bool:
        return True

    def write(self, text: str) -> int:
        *lines, self._pending = (self._pending + text.replace("\r", "")).split("\n")
        for line in lines:
            self._write_line(line)
        return len(text)

    # close() của lớp cha tự gọi flush().
    def flush(self) -> None:
        if self._pending:
            line, self._pending = self._pending, ""
            self._write_line(line)
