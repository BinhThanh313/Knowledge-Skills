import importlib
from concurrent.futures import ThreadPoolExecutor

from design_patterns.singleton.example.app_config import AppConfig, settings

TASK_COUNT = 100


def test_app_config_many_threads_is_same_object(monkeypatch):
    # Xóa instance cũ để các thread tranh nhau tạo lần đầu.
    monkeypatch.setattr(AppConfig, "_instance", None)

    with ThreadPoolExecutor(max_workers=16) as pool:
        instances = list(pool.map(lambda _: AppConfig(), range(TASK_COUNT)))

    assert all(instance is AppConfig() for instance in instances)


def test_settings_many_threads_import_is_same_object():
    with ThreadPoolExecutor(max_workers=16) as pool:
        modules = list(pool.map(lambda _: importlib.import_module("design_patterns.singleton.example.app_config"), range(TASK_COUNT)))

    assert all(module.settings is settings for module in modules)


def test_app_config_called_again_does_not_reload():
    loaded_at = AppConfig().loaded_at
    assert AppConfig().loaded_at is loaded_at
