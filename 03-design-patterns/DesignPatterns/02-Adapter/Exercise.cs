namespace DesignPatterns.Adapter;

public class KelvinSensor
{
    public double Kelvin { get; }

    public KelvinSensor(double kelvin)
    {
        Kelvin = kelvin;
    }
}

public class KelvinAdapter : IThermometer
{
    private readonly KelvinSensor sensor;

    public KelvinAdapter(KelvinSensor sensor)
    {
        this.sensor = sensor;
    }

    public double ReadCelsius()
    {
        ArgumentOutOfRangeException.ThrowIfNegative(sensor.Kelvin);
        return sensor.Kelvin - 273.15;
    }
}
