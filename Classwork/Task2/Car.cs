
public class Car : IMovable
{
    private string Color;
    private double Speed;
    private string Model;

    public Car(string color, double speed, string model)
    {
        Color = color;
        Speed = speed;
        Model = model;
    }

    public string MoveLeft()
    {
        return $"Car: {Model} is moving left at speed {Speed} km/h.";
    }

    public string MoveRight()
    {
        return $"Car: {Model} is moving right at speed {Speed} km/h.";
    }
}