using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad2
{
    public class Tochka
    {
        private double x, y;
        public void Vuvedi()
        {
            Console.Write("Vuvedi tochka x: ");
            x = double.Parse(Console.ReadLine());
            Console.Write("Vuvedi tochka y: ");
            y = double.Parse(Console.ReadLine());
        }
        public void Izvedi()
        {
            Console.WriteLine("Tochka: x = {0}, y = {1}", x, y);
        }

        public void Translaciq(double vx, double vy)
        {
            x = x + vx;
            y = y + vy;
        }
        public void Rotaciq(double a)
        {
            double x1 = x * Math.Cos(a) - y * Math.Sin(a);
            double y1 = x * Math.Sin(a) + y * Math.Cos(a);
            x = x1;
            y = y1;
        }

        public void Scaling(double kx, double ky)
        {
            x = x * kx;
            y = y * ky;
        }

    }
}
