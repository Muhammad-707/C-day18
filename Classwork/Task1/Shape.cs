
using System.ComponentModel;

public abstract class Shape
{
    protected string description = "";
    public abstract double CalculateArea();
    public virtual string PrintDescription()
    {
        return "This is a generic shape.";
    }
}





