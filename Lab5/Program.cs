/*Да се създаде конзолно приложение, с което се декларират класове описващи следните фигури:
-триъгълник
-кръг
-правоъгълнк
Всеки един от тези класове да съдържа мтоди за въвеждане стойностите на полета, извеждане стойностите на полетата и намиране лицето 
на фигерата. Да се създаде демонстрационна програма, с която се дефинират обекти от класовете и се намират лицата на фигурите.
*/

using System;


namespace Lab5
{
    class Program
    {
        static void Main(string[] args)
        {
            int izbor;

            do
            {
                Console.WriteLine("\n--- MENU ---");
                Console.WriteLine("1. Pravoagalnik");
                Console.WriteLine("2. Triagalnik");
                Console.WriteLine("3. Krag");
                Console.WriteLine("0. Izhod");
                Console.Write("Izbor: ");

                int.TryParse(Console.ReadLine(), out izbor);

                switch (izbor)
                {
                    case 1:
                        Rectangle rect = new Rectangle();
                        rect.Input();
                        rect.Output();
                        Console.WriteLine("Lice = " + rect.Area());
                        break;

                    case 2:
                        Triangle tri = new Triangle();
                        tri.Input();
                        tri.Output();
                        Console.WriteLine("Lice = " + tri.Area());
                        break;

                    case 3:
                        Circle circle = new Circle();
                        circle.Input();
                        circle.Output();
                        Console.WriteLine("Lice = " + circle.Area());
                        break;

                    case 0:
                        Console.WriteLine("Krai na programata.");
                        break;

                    default:
                        Console.WriteLine("Nevaliden izbor!");
                        break;
                }

            } while (izbor != 0);
        }
    }
}