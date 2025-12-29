public class Lock : IDevice
{
    public bool IsLocked { get; private set; }

    public void TurnOn()
    {
        IsLocked = true;
        Console.WriteLine("Door is LOCKED");
    }

    public void TurnOff()
    {
        IsLocked = false;
        Console.WriteLine("Door is UNLOCKED");
    }
}
