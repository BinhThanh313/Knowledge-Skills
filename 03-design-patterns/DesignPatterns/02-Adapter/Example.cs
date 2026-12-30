namespace DesignPatterns.Adapter;

public interface ITemperatureReader
{
    double ReadCelsius();
}

public class OldSensor
{
    private readonly double fahrenheit;

    public OldSensor(double fahrenheit)
    {
        this.fahrenheit = fahrenheit;
    }

    public double ReadFahrenheit() => fahrenheit;
}

public class FahrenheitToCelsius : ITemperatureReader
{
    private readonly OldSensor sensor;

    public FahrenheitToCelsius(OldSensor sensor)
    {
        this.sensor = sensor;
    }

    public double ReadCelsius()
    {
        return (sensor.ReadFahrenheit() - 32) * 5.0 / 9;
    }
}

public static class Example
{
    public static string Run()
    {
        ITemperatureReader reader = new FahrenheitToCelsius(new OldSensor(77));
        return $"77 °F → {reader.ReadCelsius()} °C";
    }
}
