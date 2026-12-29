using DesignPatterns.Adapter;

namespace DesignPatterns.Tests.Adapter;

public class ExerciseTests
{
    [Theory]
    [InlineData(273.15, 0)]
    [InlineData(298.15, 25)]
    public void Adapter_ConvertsKelvin(double kelvin, double expected)
    {
        IThermometer thermometer = new KelvinAdapter(new KelvinSensor(kelvin));

        Assert.Equal(expected, thermometer.ReadCelsius(), precision: 6);
    }

    [Fact]
    public void Adapter_RejectsNegativeKelvin()
    {
        var thermometer = new KelvinAdapter(new KelvinSensor(-1));

        Assert.Throws<ArgumentOutOfRangeException>(() => thermometer.ReadCelsius());
    }
}
