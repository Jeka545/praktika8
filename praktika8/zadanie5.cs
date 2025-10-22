using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace praktika8
{
    internal class zadanie5
    {
        static void Main(string[] args)
        {
            Console.Write("Введите число n (0-20): ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out int n))
            {
                if (n >= 0 && n <= 20)
                {
                    long result = CalculateFactorial(n);
                    Console.WriteLine($"Факториал {n}! = {result}");
                }
                else
                {
                    Console.WriteLine("Ошибка: число должно быть в диапазоне 0-20.");
                }
            }
            else
            {
                Console.WriteLine("Ошибка: введите корректное число.");
            }
        }
        static long CalculateFactorial(int n)
        {
            long factorial = 1;
            for (int i = 2; i <= n; i++)
            {
                factorial *= i;
            }
            return factorial;
        }
    }
}
