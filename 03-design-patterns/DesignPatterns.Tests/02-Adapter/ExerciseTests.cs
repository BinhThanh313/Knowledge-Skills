using DesignPatterns.Adapter;

namespace DesignPatterns.Tests.Adapter;

public class ExerciseTests
{
    [Theory]
    [InlineData(273.15, 0)]
    [InlineData(298.15, 25)]
    public void Kelvin_ToCelsius(double kelvin, double expectedCelsius)
    {
        ITemperatureReader reader = new KelvinToCelsius(new KelvinSensor(kelvin));

        Assert.Equal(expectedCelsius, reader.ReadCelsius(), precision: 6);
    }

    [Fact]
    public void Kelvin_BelowZero_ThrowsError()
    {
        var reader = new KelvinToCelsius(new KelvinSensor(-1));

        Assert.Throws<ArgumentOutOfRangeException>(() => reader.ReadCelsius());
    }
}
