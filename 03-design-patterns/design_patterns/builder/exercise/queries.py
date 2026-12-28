from typing import Self


class QueryBuilder:
    """Sinh câu SELECT đơn giản.

    Chuỗi truyền vào được ghép thẳng vào SQL, nên chỉ dùng với chuỗi do lập trình viên viết;
    giá trị người dùng nhập phải đi qua tham số (ví dụ where("Id = :id")).
    """

    def __init__(self) -> None:
        self._columns: list[str] = []
        self._conditions: list[str] = []
        self._orderings: list[str] = []
        self._table = ""
        self._limit: int | None = None

    def select(self, *columns: str) -> Self:
        self._columns.extend(columns)
        return self

    # Có dấu "_" ở cuối vì from là từ khóa của Python.
    def from_(self, table: str) -> Self:
        self._table = table
        return self

    def where(self, condition: str) -> Self:
        self._conditions.append(condition)
        return self

    def order_by(self, column: str, *, desc: bool = False) -> Self:
        self._orderings.append(f"{column} DESC" if desc else column)
        return self

    def limit(self, count: int) -> Self:
        if count <= 0:
            raise ValueError("limit phải lớn hơn 0.")
        self._limit = count
        return self

    def build(self) -> str:
        if not self._table.strip():
            raise ValueError("Thiếu from_.")

        clauses = [f"SELECT {', '.join(self._columns) or '*'}", f"FROM {self._table}"]
        if self._conditions:
            clauses.append(f"WHERE {self._format_conditions()}")
        if self._orderings:
            clauses.append(f"ORDER BY {', '.join(self._orderings)}")
        if self._limit is not None:
            clauses.append(f"LIMIT {self._limit}")
        return " ".join(clauses)

    def _format_conditions(self) -> str:
        if len(self._conditions) == 1:
            return self._conditions[0]
        # Bọc ngoặc khi có nhiều điều kiện, vì AND được tính trước OR.
        return " AND ".join(f"({condition})" for condition in self._conditions)


# ----- Step Builder: mỗi bước là một class, chỉ có những hàm được gọi tiếp theo -----


def select(*columns: str) -> "FromStep":
    """Bước đầu. Trả về FromStep chỉ có from_, nên không thể gọi build khi quên from_."""
    return FromStep(QueryBuilder().select(*columns))


class FromStep:
    def __init__(self, query: QueryBuilder) -> None:
        self._query = query

    def from_(self, table: str) -> "QueryStep":
        return QueryStep(self._query.from_(table))


class QueryStep:
    def __init__(self, query: QueryBuilder) -> None:
        self._query = query

    def where(self, condition: str) -> Self:
        self._query.where(condition)
        return self

    def order_by(self, column: str, *, desc: bool = False) -> Self:
        self._query.order_by(column, desc=desc)
        return self

    def limit(self, count: int) -> Self:
        self._query.limit(count)
        return self

    def build(self) -> str:
        return self._query.build()
