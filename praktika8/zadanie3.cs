using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace praktika8
{
    internal class zadanie3
    {
        static void Main(string[] args)
        {
            Console.Write("Введите число: ");
            if (!int.TryParse(Console.ReadLine(), out int number))
            {
                Console.WriteLine("Ошибка: введите корректное число.");
                return;
            }
            Console.Write("Введите величину увеличения: ");
            if (!int.TryParse(Console.ReadLine(), out int increase))
            {
                Console.WriteLine("Ошибка: величина увеличения должна быть неотрицательной.");
                return;
            }
            if (increase < 0)
            {
                Console.WriteLine("Ошибка: величина увеличения должна быть неотрицательной.");
                return;
            }
            Console.WriteLine($"До увеличения: {number}");
            IncreaseNumber(ref number, increase);
            Console.WriteLine($"После увеличения: {number}");
        }
        static void IncreaseNumber(ref int num1, int num2)
        {
            num1 += num2;
        }
    }
}