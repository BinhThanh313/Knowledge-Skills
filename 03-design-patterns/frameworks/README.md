# Thử pattern với framework

Khu vực để đưa các pattern đã học vào framework thật. Mỗi framework một thư mục, dùng lại code trong [design_patterns](../design_patterns/).

Quy tắc: `frameworks` import `design_patterns`, không làm ngược lại. Nhờ vậy pattern vẫn chạy và test được khi không cài framework nào, và cùng một pattern thử được với nhiều framework.

| Thư mục | Framework | Đã có |
| --- | --- | --- |
| [fastapi_shop](fastapi_shop/) | FastAPI | Strategy: chọn cách giao hàng ở `POST /checkout` |

## Chạy thử

Từ thư mục `03-design-patterns`:

```bash
python -m pip install -e ".[dev,fastapi]"
python -m uvicorn frameworks.fastapi_shop.main:app --reload
```

Mở <http://127.0.0.1:8000/docs> để gọi thử API. Chạy test:

```bash
python -m pytest tests/frameworks
```

## Bài tự làm

Làm tiếp trong `fastapi_shop`, mỗi bài một endpoint hoặc một dependency, kèm test trong `tests/frameworks`.

| Pattern | Thử gì trong FastAPI | Dùng lại |
| --- | --- | --- |
| Factory Method | `POST /payments`: chọn cổng thanh toán theo `method` | [payments.py](../design_patterns/factory_method/exercise/payments.py) |
| Builder | `GET /users`: ghép câu SQL từ các bộ lọc trên query string, giá trị đi qua tham số | [queries.py](../design_patterns/builder/exercise/queries.py) |
| Singleton | Hàm `get_settings()` có `@cache`, đưa vào bằng `Depends`; thử thay bằng `app.dependency_overrides` khi test | [app_config.py](../design_patterns/singleton/example/app_config.py) |
| Adapter | `GET /weather/{city}`: gọi `FallbackWeatherProvider`, thành phố sai trả 404 | [weather.py](../design_patterns/adapter/exercise/weather.py) |
| Decorator | Bọc repository bằng cache và log ngay trong dependency, endpoint không đổi | [product_repositories.py](../design_patterns/decorator/example/product_repositories.py) |
| Facade | `POST /orders`: endpoint chỉ gọi `OrderFacade.place_order` | [order_facade.py](../design_patterns/facade/example/order_facade.py) |
| Observer | Đặt hàng xong thì báo cho các observer, chạy bằng `BackgroundTasks` | [order_events.py](../design_patterns/observer/example/order_events.py) |
| Chain of Responsibility | Middleware chặn request thiếu token, trả 401 | [wsgi_middleware.py](../design_patterns/chain_of_responsibility/stdlib/wsgi_middleware.py) (ý tưởng; FastAPI dùng ASGI nên phải viết lại) |
| Template Method | `POST /import`: nhận file CSV hoặc JSON rồi chạy importer | [importers.py](../design_patterns/template_method/exercise/importers.py) |

## Thêm framework khác

1. Tạo thư mục mới cạnh `fastapi_shop`, ví dụ `flask_shop` hoặc `django_shop`.
2. Thêm một nhóm trong `[project.optional-dependencies]` của [pyproject.toml](../pyproject.toml), ví dụ `flask = ["flask"]`.
3. Viết test trong `tests/frameworks`, mở đầu bằng `pytest.importorskip("flask")` để máy chưa cài thì bỏ qua thay vì báo lỗi.
