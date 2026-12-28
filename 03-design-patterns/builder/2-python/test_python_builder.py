"""Builder có sẵn trong Python."""

import io
from argparse import ArgumentParser
from email import message_from_bytes, policy
from email.message import EmailMessage


def test_string_io_write_steps_builds_string():
    buffer = io.StringIO()
    for part in ("Xin chào", ", ", "An", "!"):
        buffer.write(part)
    assert buffer.getvalue() == "Xin chào, An!"


def test_argument_parser_add_steps_builds_parser():
    parser = ArgumentParser()
    parser.add_argument("path")
    parser.add_argument("--page", type=int, default=1)

    args = parser.parse_args(["orders", "--page", "2"])

    assert (args.path, args.page) == ("orders", 2)


def test_email_message_special_characters_in_header_are_encoded():
    # Tự nối chuỗi sẽ hỏng vì header của email chỉ được chứa ASCII.
    message = EmailMessage()
    message["To"] = "a@x.com"
    message["Subject"] = "Báo cáo"

    raw = message.as_bytes()

    assert raw.isascii()
    assert message_from_bytes(raw, policy=policy.default)["Subject"] == "Báo cáo"
