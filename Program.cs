using System;

namespace FirstLab
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ввежите первое число");
            int a = Convert .ToInt32(Console.ReadLine());

            Console.WriteLine("Ввежите второе число");
            int b = Convert.ToInt32(Console.ReadLine());

            int sum = a + b;
            Console.WriteLine("Сумма = " + sum);
            Console.ReadKey(); 


        }
    }
}