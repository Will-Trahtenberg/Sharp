
using System;

class Program
{
    class Plant
    {
        public double m;

        public void Calculation(double n)
        {
            double container = (n - m) / 2;
            double plant = container + m;

            Console.WriteLine($"Стоимость контейнера: {container:F2} руб.");
            Console.WriteLine($"Стоимость растения: {plant:F2} руб.");
        }
    }

    static void Main()
    {
        Plant flower = new Plant();

        Console.Write("Введите разницу в стоимости m: ");
        flower.m = Convert.ToDouble(Console.ReadLine());

        Console.Write("Введите общую стоимость n: ");
        double n = Convert.ToDouble(Console.ReadLine());

        flower.Calculation(n);
    }
}
