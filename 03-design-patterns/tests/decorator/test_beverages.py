import pytest

from design_patterns.decorator.exercise.beverages import CheeseFoam, Coffee, ExtraShot, MilkTea, Pearl, SizeL, Topping


def test_cost_base_beverages_return_base_price():
    assert MilkTea().cost() == 30_000
    assert Coffee().cost() == 25_000


def test_cost_each_topping_adds_its_price():
    assert Pearl(MilkTea()).cost() == 35_000
    assert CheeseFoam(MilkTea()).cost() == 40_000
    assert ExtraShot(Coffee()).cost() == 33_000


def test_description_many_layers_lists_them_in_wrapping_order():
    beverage = SizeL(CheeseFoam(Pearl(MilkTea())))
    assert beverage.description == "Trà sữa + trân châu + kem phô mai (size L)"


def test_cost_size_l_outside_or_inside_topping_differs():
    assert SizeL(Pearl(MilkTea())).cost() == 42_000  # (30.000 + 5.000) x 1,2
    assert Pearl(SizeL(MilkTea())).cost() == 41_000  # 30.000 x 1,2 + 5.000


def test_extra_shot_on_milk_tea_raises():
    with pytest.raises(ValueError):
        ExtraShot(MilkTea())


def test_extra_shot_on_coffee_with_other_layers_is_allowed():
    assert ExtraShot(SizeL(Pearl(Coffee()))).topping_count == 2


def test_topping_fourth_one_raises():
    # SizeL nằm giữa không được tính là topping và không làm mất số đếm.
    three_toppings = Pearl(SizeL(Pearl(Pearl(MilkTea()))))
    assert three_toppings.topping_count == Topping.MAX_TOPPINGS
    with pytest.raises(ValueError):
        CheeseFoam(three_toppings)
