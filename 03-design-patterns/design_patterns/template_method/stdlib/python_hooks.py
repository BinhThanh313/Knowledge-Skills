import json
from datetime import date
from html.parser import HTMLParser


class LinkCollector(HTMLParser):
    """HTMLParser.feed giữ khung duyệt HTML, ta chỉ override bước xử lý thẻ mở."""

    def __init__(self) -> None:
        super().__init__()
        self.links: list[str] = []

    def handle_starttag(self, tag: str, attrs: list[tuple[str, str | None]]) -> None:
        href = dict(attrs).get("href")
        if tag == "a" and href:
            self.links.append(href)


class VietnameseDateEncoder(json.JSONEncoder):
    """JSONEncoder giữ khung duyệt object, ta chỉ viết bước đổi ngày sang dạng dd/mm/yyyy."""

    def default(self, o: object) -> object:
        if isinstance(o, date):
            return o.strftime("%d/%m/%Y")
        return super().default(o)  # kiểu lạ: để lớp cha ném TypeError
