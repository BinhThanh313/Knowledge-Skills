"""Singleton có sẵn trong Python và lỗi captive dependency."""

import importlib
import json
import logging
import sqlite3
from contextlib import closing
from functools import cache

import pytest


class Service:
    pass


class ReportService:
    def __init__(self, connection: sqlite3.Connection) -> None:
        self._connection = connection

    def count(self) -> int:
        return self._connection.execute("SELECT 1").fetchone()[0]


def test_shared_objects_accessed_twice_are_same_object():
    assert type(None)() is None
    assert importlib.import_module("json") is json
    assert logging.getLogger("shop") is logging.getLogger("shop")


def test_cached_factory_shares_one_instance():
    @cache
    def get_service() -> Service:
        return Service()

    assert get_service() is get_service()


def test_plain_factory_creates_new_instance_each_time():
    def get_service() -> Service:
        return Service()

    assert get_service() is not get_service()


def test_captive_dependency_singleton_holds_closed_connection():
    @cache
    def get_report_service() -> ReportService:
        return ReportService(connection)

    # Request 1: service sống mãi, nhưng kết nối chỉ sống trong request này.
    with closing(sqlite3.connect(":memory:")) as connection:
        assert get_report_service().count() == 1

    # Request 2: service vẫn giữ kết nối cũ đã đóng.
    with closing(sqlite3.connect(":memory:")) as connection:
        with pytest.raises(sqlite3.ProgrammingError):
            get_report_service().count()
