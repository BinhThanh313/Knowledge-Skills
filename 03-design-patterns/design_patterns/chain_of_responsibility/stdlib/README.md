# Chain of Responsibility trong Python

- Middleware của Django, FastAPI/Starlette, WSGI: gọi app bên trong để chuyển tiếp, không gọi là dừng chuỗi (vd. trả 401).
- `logging`: log được chuyển từ logger con lên logger cha; `propagate = False` thì dừng.
- `urllib.request.build_opener`: chuỗi handler cho redirect, cookie, proxy.

Ví dụ: tự viết middleware WSGI. Middleware này dừng chuỗi khi thiếu token, nên request không tới app.

```python
class RequireTokenMiddleware:
    """Dừng chuỗi với 401 khi request chưa có token, không gọi tới app bên trong."""

    def __init__(self, app: WSGIApplication) -> None:
        self._app = app

    def __call__(self, environ: WSGIEnvironment, start_response: StartResponse) -> Iterable[bytes]:
        if "HTTP_AUTHORIZATION" not in environ:
            start_response("401 Unauthorized", [("Content-Type", "text/plain")])
            return [b"Unauthorized"]
        return self._app(environ, start_response)


app = RequireTokenMiddleware(CorrelationIdMiddleware(app, "abc"))
```

Code: [`wsgi_middleware.py`](wsgi_middleware.py)

Test cho các ví dụ: [`test_stdlib.py`](../../../tests/chain_of_responsibility/test_stdlib.py)
