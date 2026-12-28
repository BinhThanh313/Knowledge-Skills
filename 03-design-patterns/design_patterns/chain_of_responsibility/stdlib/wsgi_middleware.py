from collections.abc import Iterable
from wsgiref.types import StartResponse, WSGIApplication, WSGIEnvironment


class RequireTokenMiddleware:
    """Dừng chuỗi với 401 khi request chưa có token, không gọi tới app bên trong."""

    def __init__(self, app: WSGIApplication) -> None:
        self._app = app

    def __call__(self, environ: WSGIEnvironment, start_response: StartResponse) -> Iterable[bytes]:
        if "HTTP_AUTHORIZATION" not in environ:
            start_response("401 Unauthorized", [("Content-Type", "text/plain")])
            return [b"Unauthorized"]
        return self._app(environ, start_response)


class CorrelationIdMiddleware:
    """Gắn mã theo dõi rồi luôn chuyển tiếp."""

    ENVIRON_KEY = "HTTP_X_CORRELATION_ID"

    def __init__(self, app: WSGIApplication, correlation_id: str) -> None:
        self._app = app
        self._correlation_id = correlation_id

    def __call__(self, environ: WSGIEnvironment, start_response: StartResponse) -> Iterable[bytes]:
        return self._app({**environ, self.ENVIRON_KEY: self._correlation_id}, start_response)
