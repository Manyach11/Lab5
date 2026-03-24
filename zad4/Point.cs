using System;

class Point
{
    private int x, y;

    public int GetX()
    {
        return x;
    }

    public int GetY()
    {
        return y;
    }

    public void Input()
    {
        Console.Write("x = ");
        x = int.Parse(Console.ReadLine());

        Console.Write("y = ");
        y = int.Parse(Console.ReadLine());
    }

    public void Output()
    {
        Console.WriteLine($"Point({x}, {y})");
    }
}