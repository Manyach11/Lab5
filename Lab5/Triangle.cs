using System;

class Triangle
{
    private double a, ha;

    public void Input()
    {
        Console.Write("Strana a = ");
        a = double.Parse(Console.ReadLine());

        Console.Write("Visochina ha = ");
        ha = double.Parse(Console.ReadLine());
    }

    public void Output()
    {
        Console.WriteLine($"Triagalnik: a={a}, ha={ha}");
    }

    public double Area()
    {
        return (a * ha) / 2;
    }
}