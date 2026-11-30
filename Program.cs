using System;

class Program
{
    class Numbers
    {
        public int n;
        public void Calculation(int m)
        {
            Random random = new Random();
            int sum = 0;
            int count = 0;

            Console.WriteLine("Слагаемые:");

            for (int i = 0; i < n; i++)
            {
                int number = random.Next(0, m + 1);
                if (number % 2 == 0)
                {
                    Console.Write(number + " ");
                    sum += number;
                    count++;
                }
            }
            Console.WriteLine();
            Console.WriteLine($"Количество слагаемых: {count}");
            Console.WriteLine($"Сумма: {sum}");
        }
    }

    static void Main()
    {
        Numbers numbers = new Numbers();

        Console.Write("Введите количество случайных чисел n: ");
        numbers.n = Convert.ToInt32(Console.ReadLine());

        Console.Write("Введите верхнюю границу m: ");
        int m = Convert.ToInt32(Console.ReadLine());

        numbers.Calculation(m);
    }
}
