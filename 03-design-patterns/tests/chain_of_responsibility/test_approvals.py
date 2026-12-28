import pytest

from design_patterns.chain_of_responsibility.example.approvals import REJECTED, Director, Manager, TeamLead


@pytest.mark.parametrize(
    ("amount", "expected"),
    [
        (1_000_000, "Trưởng nhóm"),
        (1_000_001, "Trưởng phòng"),
        (10_000_000, "Trưởng phòng"),
        (50_000_000, "Giám đốc"),
        (50_000_001, "Từ chối"),
    ],
)
def test_handle_full_chain_routes_to_first_approver_within_limit(amount, expected):
    chain = TeamLead()
    chain.set_next(Manager()).set_next(Director())

    assert chain.handle(amount) == expected


def test_handle_no_next_approver_is_rejected():
    assert TeamLead().handle(1_000_001) == REJECTED


# Mắc xích đứng riêng vẫn chạy được, và lắp sai thứ tự cho kết quả sai.
def test_handle_wrong_order_skips_lower_approver():
    chain = Director()
    chain.set_next(TeamLead())
    assert chain.handle(500_000) == "Giám đốc"
