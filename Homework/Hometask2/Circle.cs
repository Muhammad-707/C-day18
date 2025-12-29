
public class Circle : Shape
{
    private double Radius;
    
    public Circle(double radius, string color)
    : base(color)
    {
        Radius = radius;
    }
}