using System;

abstract class Shape
{
    public abstract double area();
    public abstract double perimeter();
    public abstract double sides();
}


class Circle : Shape
{
    private double radius;

    public Circle(double radius)
    {
        this.radius = radius;
    }

    public override double area()
    {
        return Math.PI * Math.Pow(radius, 2);
    }

    public override double perimeter()
    {
        return 2 * Math.PI * radius;
    }

    public override double sides()
    {
        return 1;
    }
}


class Rectangle : Shape
{
    private double height;
    private double width;

    public Rectangle(double height, double width)
    {
        this.height = height;
        this.width = width;
    }

    public override double area()
    {
        return height * width;
    }

    public override double perimeter()
    {
        return 2 * (height + width);
    }

    public override double sides()
    {
        return 4;
    }
}

class EquilateralTriangle : Shape
{
    private double length;

    public EquilateralTriangle(double length)
    {
        this.length = length;
    }

    public override double area()
    {
        return (Math.Sqrt(3) / 4) * length * length;
    }

    public override double perimeter()
    {
        return 3 * length;
    }

    public override double sides()
    {
        return 3;
    }
}
