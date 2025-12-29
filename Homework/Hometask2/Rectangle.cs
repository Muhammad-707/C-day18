
public class Rectangle : Shape
{
    private double Length;
    private double Width;

    public Rectangle(double length, double width, string color) : base(color)
    {
        Length = length;
        Width = width;
    }
}