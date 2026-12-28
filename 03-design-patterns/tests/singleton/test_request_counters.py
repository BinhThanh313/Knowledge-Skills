from collections.abc import Callable
from concurrent.futures import ThreadPoolExecutor

from design_patterns.singleton.exercise.request_counters import (
    GlobalReportService,
    GlobalRequestCounter,
    InMemoryRequestCounter,
    ReportService,
    RequestCounter,
)

TASK_COUNT = 1_000


def run_in_threads(action: Callable[[], None]) -> None:
    with ThreadPoolExecutor(max_workers=16) as pool:
        for future in [pool.submit(action) for _ in range(TASK_COUNT)]:
            future.result()


class TestGlobalRequestCounter:
    def test_increment_many_tasks_counts_every_call(self):
        # Không thể đòi count == 1000 vì trạng thái dùng chung: test khác có thể đã tăng trước đó.
        before = GlobalRequestCounter().count

        run_in_threads(GlobalRequestCounter().increment)

        assert GlobalRequestCounter().count == before + TASK_COUNT

    def test_create_report_global_service_increments_shared_counter(self):
        before = GlobalRequestCounter().count
        GlobalReportService().create_report("Doanh thu")
        assert GlobalRequestCounter().count == before + 1


class FakeCounter(RequestCounter):
    count = 0

    def increment(self) -> None:
        self.count += 1


class TestRequestCounter:
    def test_increment_many_tasks_counts_every_call(self):
        counter = InMemoryRequestCounter()
        run_in_threads(counter.increment)
        assert counter.count == TASK_COUNT

    def test_create_report_fake_counter_increments_once(self):
        counter = FakeCounter()
        assert ReportService(counter).create_report("Doanh thu") == "Báo cáo: Doanh thu"
        assert counter.count == 1

    def test_create_report_two_services_share_injected_counter(self):
        counter = InMemoryRequestCounter()

        ReportService(counter).create_report("A")
        ReportService(counter).create_report("B")

        assert counter.count == 2
