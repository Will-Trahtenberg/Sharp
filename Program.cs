using System;
using System.Collections.Generic;
using System.Linq;
class Program
{
    class Mdop
    {
        public double A = 1, B = 0, C = 0, D = -2;
        public void Calculation()
        {
            double a = 0, b = 2, x0;

            double x1 = A * a * a * a + B * a * a + C * a + D;
            double x2 = A * b * b * b + B * b * b + C * b + D;

            if (x1 * x2 > 0)
            {
                Console.WriteLine("Нет корней");
                return;
            }
            while(b - a >= 0.001)
            {
                x0 = (a + b) / 2;
                double x3 = A * x0 * x0 * x0 + B * x0 * x0 + C * x0 + D;
                
                if(x3 == 0)
                {
                    Console.WriteLine($"Корень уравнения: x = {x3:F3}");
                    return;
                }
                if(x1 * x3 < 0)
                {
                    b = x0;
                    x2 = x3;
                }
                else
                {
                    a = x0;
                    x1 = x3;
                }
            }
            x0 = (a + b)/2;
            Console.WriteLine($"Корень уравнения: x = {x0:F3}");
        }
    }
    static void Main()
    {
        Mdop equation = new Mdop();
        equation.Calculation();
    }
}