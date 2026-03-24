using System;
using zad2;

class Program
{
    static void Main()
    {
        Tochka[] tochki = new Tochka[3];

        
        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine("Tochka " + (i + 1));
            tochki[i] = new Tochka();
            tochki[i].Vuvedi();
        }

        int izbor;
        do
        {
            Console.WriteLine("\n--- MENU ---");
            Console.WriteLine("1. Izvejdi tochkite");
            Console.WriteLine("2. Translaciq");
            Console.WriteLine("3. Rotaciq");
            Console.WriteLine("4. Mashtabirane");
            Console.WriteLine("0. Izhod");
            Console.Write("Izbor: ");
            izbor = int.Parse(Console.ReadLine());

            if (izbor >= 2 && izbor <= 4)
            {
                Console.Write("Izberi tochka (1-3): ");
                int index = int.Parse(Console.ReadLine()) - 1;

                if (index < 0 || index > 2)
                {
                    Console.WriteLine("Nevaliden izbor!");
                    continue;
                }

                switch (izbor)
                {
                    case 2:
                        Console.Write("Vuvedi vx: ");
                        double vx = double.Parse(Console.ReadLine());
                        Console.Write("Vuvedi vy: ");
                        double vy = double.Parse(Console.ReadLine());
                        tochki[index].Translaciq(vx, vy);
                        break;

                    case 3:
                        Console.Write("Vuvedi ugul (v radiani): ");
                        double a = double.Parse(Console.ReadLine());
                        tochki[index].Rotaciq(a);
                        break;

                    case 4:
                        Console.Write("Vuvedi kx: ");
                        double kx = double.Parse(Console.ReadLine());
                        Console.Write("Vuvedi ky: ");
                        double ky = double.Parse(Console.ReadLine());
                        tochki[index].Scaling(kx, ky);
                        break;
                }
            }
            else if (izbor == 1)
            {
                for (int i = 0; i < 3; i++)
                {
                    Console.Write("Tochka " + (i + 1) + ": ");
                    tochki[i].Izvedi();
                }
            }

        } while (izbor != 0);
    }
}