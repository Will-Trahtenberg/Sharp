
using System;

class Program
{
    class Kramer
    {
        public void Calculation()
        {
            Console.WriteLine("Введите коэффициенты для системы уравнений:");
            Console.Write("Введите a1: ");
            double a1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Введите b1: ");
            double b1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Введите c1: ");
            double c1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Введите a2: ");
            double a2 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Введите b2: ");
            double b2 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Введите c2: ");
            double c2 = Convert.ToDouble(Console.ReadLine());

            double D = a1 * b2 - a2 * b1;
            double Dx = c1 * b2 - c2 * b1;
            double Dy = a1 * c2 - a2 * c1;

            Console.WriteLine();

            // Проверка главного определителя
            if (D == 0)
            {
                if (Dx == 0 && Dy == 0)
                {
                Console.WriteLine("Система имеет бесконечно много решений.");
                }
                else
                {
                    Console.WriteLine("Система не имеет решений.");
                }
                return;
            }

            double x = Dx / D;
            double y = Dy / D;

            Console.WriteLine("Результат:");
            Console.WriteLine($"D = {D:F3}");
            Console.WriteLine($"Dx = {Dx:F3}");
            Console.WriteLine($"Dy = {Dy:F3}");
            Console.WriteLine($"x = {x:F3}");
            Console.WriteLine($"y = {y:F3}");
            Console.WriteLine();
        }
    }

    static void Main()
    {
        Kramer equation = new Kramer();
        equation.Calculation();

        Kramer equation1 = new Kramer();
        equation1.Calculation();

        Kramer equation2 = new Kramer();
        equation2.Calculation();
    }
}
