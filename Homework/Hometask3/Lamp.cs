
public class Lamp : IDevice
{
    public int Brightness { get; set; }

    public void TurnOn()
    {
        System.Console.WriteLine("Lamp is turned ON");
    }

    public void TurnOff()
    {
        System.Console.WriteLine("Lamp is turned OFF");
    }

    public void SetBrightness(int value)
    {
        Brightness = value;
        System.Console.WriteLine($"Lamp brightness set to {Brightness}");
    }
}
