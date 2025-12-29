
public class Bus : IMovable
{
    private string Color;
    private double Speed;
    private string Model;

    public Bus(string color, double speed, string model)
    {
        Color = color;
        Speed = speed;
        Model = model;
    }

    public string MoveLeft()
    {
        return $"Bus: {Model} is moving left at speed {Speed} km/h.";
    }

    public string MoveRight()
    {
        return $"Bus: {Model} is moving right at speed {Speed} km/h.";
    }
}