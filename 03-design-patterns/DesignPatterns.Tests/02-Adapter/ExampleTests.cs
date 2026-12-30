using DesignPatterns.Adapter;

namespace DesignPatterns.Tests.Adapter;

public class ExampleTests
{
    [Theory]
    [InlineData(32, 0)]
    [InlineData(77, 25)]
    [InlineData(33, 0.555556)]
    public void Fahrenheit_ToCelsius(double fahrenheit, double expectedCelsius)
    {
        ITemperatureReader reader = new FahrenheitToCelsius(new OldSensor(fahrenheit));

        double celsius = reader.ReadCelsius();

        Assert.Equal(expectedCelsius, celsius, precision: 6);
    }
}
