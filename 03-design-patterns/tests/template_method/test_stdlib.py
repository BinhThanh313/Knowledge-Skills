"""Python giữ khung, ta chỉ override một bước."""

import json
from datetime import date

import pytest

from design_patterns.template_method.stdlib.python_hooks import LinkCollector, VietnameseDateEncoder


def test_feed_html_calls_overridden_step_for_each_tag():
    # feed không được override, nhưng nó gọi handle_starttag của lớp con.
    collector = LinkCollector()
    collector.feed('<p><a href="/orders">Đơn hàng</a> <a>trống</a> <a href="/cart">Giỏ</a></p>')
    assert collector.links == ["/orders", "/cart"]


def test_dumps_custom_encoder_writes_vietnamese_date():
    order = {"id": 1, "placed_on": date(2025, 9, 2)}
    assert json.dumps(order, cls=VietnameseDateEncoder) == '{"id": 1, "placed_on": "02/09/2025"}'


def test_dumps_unknown_type_raises():
    with pytest.raises(TypeError):
        json.dumps(object(), cls=VietnameseDateEncoder)
