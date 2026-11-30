using System;

class Program
{
    class Aquarium
    {
        public int v;

        public void Calculation(int k)
        {
            k = v / k;
            Console.WriteLine($"Максимальное количество рыбок в аквариуме составит: {k} шт.");
        }
    }

    static void Main()
    {
        Console.WriteLine();
        Console.WriteLine("Контрольная работа по ТиПИС билет №, выполнил Шамсияров Ленар");
        Console.WriteLine("-----------------------------------------------------");
        Aquarium aquarium = new Aquarium();

        Console.Write("Введите объем аквариума: v = ");
        aquarium.v = Convert.ToInt32(Console.ReadLine());

        aquarium.Calculation(3);
    }
}