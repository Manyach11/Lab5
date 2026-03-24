using System;

class Rectangle
{
    private double width, height;

    public void Input()
    {
        Console.Write("Shirina = ");
        width = double.Parse(Console.ReadLine());

        Console.Write("Visochina = ");
        height = double.Parse(Console.ReadLine());
    }

    public void Output()
    {
        Console.WriteLine($"Pravoagalnik: width={width}, height={height}");
    }

    public double Area()
    {
        return width * height;
    }
}