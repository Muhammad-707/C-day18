
public class Circle : Shape
{
    private double radius;

    public Circle(double radius)
    {
        this.radius = radius;
        description = "Circle";
    }

    public override double CalculateArea()
    {
        return Math.PI * radius * radius;
    }

    public override string PrintDescription()
    {
        return $"Shape: {description}, Radius: {radius}";
    }
}