
public class Thermostat : IDevice
{
    public double Temperature { get; set;}

    public void TurnOn()
    {
        System.Console.WriteLine("Thermostat is turned ON");
    }

    public void TurnOff()
    {
        System.Console.WriteLine("Thermostat is turned OFF");
    }

    public void SetTemperature(double temp)
    {
        Temperature = temp;
        System.Console.WriteLine($"Temperature set to {Temperature} degrees");
    }
}

