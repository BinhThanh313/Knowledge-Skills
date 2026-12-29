using DesignPatterns.Adapter;

namespace DesignPatterns.Tests.Adapter;

public class ExampleTests
{
    [Theory]
    [InlineData(32, 0)]
    [InlineData(77, 25)]
    [InlineData(33, 0.555556)]
    public void Adapter_ConvertsFahrenheit(double fahrenheit, double expected)
    {
        IThermometer thermometer = new SensorAdapter(new OldSensor(fahrenheit));

        double value = thermometer.ReadCelsius();

        Assert.Equal(expected, value, precision: 6);
    }
}
