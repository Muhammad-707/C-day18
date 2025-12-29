
public class Rectangle : Shape
{
    private double length;
    private double width;

    public Rectangle(double length, double width)
    {
        this.length = length;
        this.width = width;
        description = "Rectangle";
    }

    public override double CalculateArea()
    {
        return length * width;
    }

    public override string PrintDescription()
    {
        return $"Shape: {description}, Length: {length}, Width: {width}";
    }
}