namespace DesignPatterns.Adapter;

public interface IThermometer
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

public class SensorAdapter : IThermometer
{
    private readonly OldSensor sensor;

    public SensorAdapter(OldSensor sensor)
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
        IThermometer thermometer = new SensorAdapter(new OldSensor(77));
        return $"77 °F → {thermometer.ReadCelsius()} °C";
    }
}
