using System;

class Program
{
    static void Main(string[] args)
    {
        // Въвеждане на правоъгълник
        Rectangle rect = new Rectangle();
        rect.Input();
        rect.Output();

        Console.Write("Broi tochki: ");
        int n = int.Parse(Console.ReadLine());

        Point[] points = new Point[n];

        // Въвеждане на точки
        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"\nTochka {i + 1}:");
            points[i] = new Point();
            points[i].Input();
        }

        // Проверка
        Console.WriteLine("\nRezultat:");
        for (int i = 0; i < n; i++)
        {
            points[i].Output();

            if (rect.PointInRectangle(points[i]))
            {
                Console.WriteLine("-> V pavoagalnika");
            }
            else
            {
                Console.WriteLine("-> Izvan pavoagalnika");
            }
        }
    }
}