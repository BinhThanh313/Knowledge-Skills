from decimal import Decimal

import pytest

from design_patterns.observer.exercise.stock_ticker import PriceAlert, PriceChange, PriceLogger, PriceObserver, StockTicker


class ThrowingObserver(PriceObserver):
    def __init__(self, error: Exception) -> None:
        self._error = error

    def on_price_changed(self, change: PriceChange) -> None:
        raise self._error


class TestStockTicker:
    # pytest gọi setup_method trước mỗi test, nên test nào cũng có ticker mới.
    def setup_method(self):
        self.errors = []
        self.ticker = StockTicker(self.errors.append)
        self.logger = PriceLogger()

    def test_update_price_new_price_notifies_with_old_and_new_price(self):
        self.ticker.subscribe("VNM", self.logger)

        self.ticker.update_price("VNM", Decimal(60))
        self.ticker.update_price("VNM", Decimal(65))

        assert self.logger.changes == (
            PriceChange("VNM", None, Decimal(60)),
            PriceChange("VNM", Decimal(60), Decimal(65)),
        )

    def test_update_price_same_price_does_not_notify(self):
        self.ticker.update_price("VNM", Decimal(60))
        self.ticker.subscribe("VNM", self.logger)

        self.ticker.update_price("VNM", Decimal(60))

        assert self.logger.changes == ()

    def test_update_price_other_symbol_does_not_notify(self):
        self.ticker.subscribe("VNM", self.logger)
        self.ticker.update_price("FPT", Decimal(100))
        assert self.logger.changes == ()

    def test_update_price_observer_raises_notifies_others_and_reports_error(self):
        error = RuntimeError()
        self.ticker.subscribe("VNM", ThrowingObserver(error))
        self.ticker.subscribe("VNM", self.logger)

        self.ticker.update_price("VNM", Decimal(60))

        assert len(self.logger.changes) == 1
        assert self.errors == [error]

    @pytest.mark.parametrize("price", [Decimal(0), Decimal(-1)])
    def test_update_price_not_positive_raises(self, price):
        with pytest.raises(ValueError):
            self.ticker.update_price("VNM", price)

    def test_close_called_twice_removes_only_its_own_subscription(self):
        first = self.ticker.subscribe("VNM", self.logger)
        self.ticker.subscribe("VNM", self.logger)

        first.close()
        first.close()
        self.ticker.update_price("VNM", Decimal(60))

        assert len(self.logger.changes) == 1

    def test_subscribe_with_statement_unsubscribes_at_the_end(self):
        with self.ticker.subscribe("VNM", self.logger):
            self.ticker.update_price("VNM", Decimal(60))
        self.ticker.update_price("VNM", Decimal(65))

        assert len(self.logger.changes) == 1


class TestPriceAlert:
    @pytest.mark.parametrize(
        ("old_price", "new_price", "expected"),
        [
            (90, 101, True),  # vượt ngưỡng
            (100, 101, True),  # từ đúng ngưỡng đi lên
            (90, 100, False),  # mới chạm ngưỡng
            (101, 105, False),  # đã ở trên, không báo lặp
            (105, 90, False),  # đi xuống
        ],
    )
    def test_on_price_changed_threshold_100_alerts_only_when_crossing_up(
        self, old_price, new_price, expected
    ):
        alerts = []
        change = PriceChange("VNM", Decimal(old_price), Decimal(new_price))
        PriceAlert(Decimal(100), alerts.append).on_price_changed(change)
        assert alerts == ([change] if expected else [])

    def test_on_price_changed_first_price_above_threshold_alerts(self):
        alerts = []
        PriceAlert(Decimal(100), alerts.append).on_price_changed(
            PriceChange("VNM", None, Decimal(101))
        )
        assert len(alerts) == 1
