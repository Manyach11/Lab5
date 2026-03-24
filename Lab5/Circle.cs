using System;

class Circle
{
    private double r;

    public void Input()
    {
        Console.Write("Radius r = ");
        r = double.Parse(Console.ReadLine());
    }

    public void Output()
    {
        Console.WriteLine($"Krag: r={r}");
    }

    public double Area()
    {
        return Math.PI * r * r;
    }
}