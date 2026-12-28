"""Chuỗi middleware WSGI, với app giả ở cuối chuỗi."""

from wsgiref.util import setup_testing_defaults

from design_patterns.chain_of_responsibility.stdlib.wsgi_middleware import CorrelationIdMiddleware, RequireTokenMiddleware


class FakeApp:
    def __init__(self) -> None:
        self.last_environ: dict | None = None

    def __call__(self, environ, start_response):
        self.last_environ = environ
        start_response("200 OK", [])
        return [b"OK"]


def get(app: FakeApp, **headers: str) -> str:
    """Gửi một request GET qua cả chuỗi và trả về status."""
    chain = RequireTokenMiddleware(CorrelationIdMiddleware(app, "abc"))
    environ = dict(headers)
    setup_testing_defaults(environ)
    statuses = []
    chain(environ, lambda status, response_headers: statuses.append(status))
    return statuses[0]


def test_get_without_token_stops_chain_with_401():
    app = FakeApp()
    assert get(app) == "401 Unauthorized"
    assert app.last_environ is None


def test_get_with_token_passes_through_every_middleware():
    app = FakeApp()
    assert get(app, HTTP_AUTHORIZATION="Bearer token") == "200 OK"
    assert app.last_environ[CorrelationIdMiddleware.ENVIRON_KEY] == "abc"
