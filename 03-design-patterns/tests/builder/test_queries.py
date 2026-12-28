import pytest

from design_patterns.builder.exercise.queries import QueryBuilder, select

FULL_QUERY = "SELECT Id, Name FROM Users WHERE Age > 18 ORDER BY Name DESC LIMIT 10"


def test_build_steps_in_any_order_returns_clauses_in_sql_order():
    sql = (
        QueryBuilder()
        .limit(10).order_by("Name", desc=True).where("Age > 18").from_("Users").select("Id", "Name")
        .build()
    )
    assert sql == FULL_QUERY


def test_build_without_select_selects_all_columns():
    assert QueryBuilder().from_("Users").build() == "SELECT * FROM Users"


def test_build_many_conditions_joins_with_and_keeping_or_groups():
    sql = QueryBuilder().from_("Users").where("Age > 18 OR IsVip = 1").where("City = :city").build()
    assert sql == "SELECT * FROM Users WHERE (Age > 18 OR IsVip = 1) AND (City = :city)"


def test_build_many_orderings_joins_with_comma():
    sql = QueryBuilder().from_("Users").order_by("City").order_by("Name", desc=True).build()
    assert sql == "SELECT * FROM Users ORDER BY City, Name DESC"


def test_build_without_from_raises():
    with pytest.raises(ValueError):
        QueryBuilder().select("Id").build()


@pytest.mark.parametrize("count", [0, -1])
def test_limit_not_positive_raises(count):
    with pytest.raises(ValueError):
        QueryBuilder().limit(count)


def test_build_step_builder_returns_same_sql():
    sql = (
        select("Id", "Name")
        .from_("Users").where("Age > 18").order_by("Name", desc=True).limit(10)
        .build()
    )
    assert sql == FULL_QUERY


# select("Id").build() bị mypy/pyright báo trước khi chạy, và lúc chạy ném AttributeError.
def test_select_step_builder_offers_only_from():
    assert [name for name in dir(select("Id")) if not name.startswith("_")] == ["from_"]
