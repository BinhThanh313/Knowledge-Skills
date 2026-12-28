import pytest

from design_patterns.builder.example.emails import EmailBuilder


def test_build_all_steps_sets_every_property():
    email = (
        EmailBuilder()
        .to("a@x.com").cc("b@x.com").cc("c@x.com")
        .subject("Báo cáo").body("Nội dung").high_priority()
        .build()
    )

    assert email.to == "a@x.com"
    assert email.cc == ("b@x.com", "c@x.com")
    assert email.subject == "Báo cáo"
    assert email.body == "Nội dung"
    assert email.is_high_priority


def test_build_only_recipient_uses_defaults():
    email = EmailBuilder().to("a@x.com").build()
    assert email.subject == EmailBuilder.DEFAULT_SUBJECT
    assert email.cc == ()
    assert not email.is_high_priority


def test_build_without_recipient_raises():
    with pytest.raises(ValueError):
        EmailBuilder().subject("Hi").build()


def test_build_builder_reused_does_not_change_earlier_email():
    builder = EmailBuilder().to("a@x.com")
    first = builder.build()
    builder.cc("b@x.com")
    assert first.cc == ()
