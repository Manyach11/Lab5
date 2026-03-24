using System;

class Rectangle
{
    private int height, width;
    private int x0, y0;

    public void Input()
    {
        Console.Write("x0 = ");
        x0 = int.Parse(Console.ReadLine());

        Console.Write("y0 = ");
        y0 = int.Parse(Console.ReadLine());

        Console.Write("height = ");
        height = int.Parse(Console.ReadLine());

        Console.Write("width = ");
        width = int.Parse(Console.ReadLine());
    }

    public void Output()
    {
        Console.WriteLine($"Rectangle: ({x0}, {y0}), w={width}, h={height}");
    }

    // ✔️ Без if
    public bool PointInRectangle(Point a)
    {
        return a.GetX() >= x0 &&
               a.GetX() <= (x0 + width) &&
               a.GetY() >= y0 &&
               a.GetY() <= (y0 + height);
    }
}