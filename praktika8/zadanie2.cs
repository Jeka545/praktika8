using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace praktika8
{
    internal class zadanie2
    {
        static void Main(string[] args)
        {
            Console.Write("Введите строку: ");
            string input = Console.ReadLine();
            Console.Write("Введите минимальную длину: ");
            if (!int.TryParse(Console.ReadLine(), out int minLength) || minLength <= 0)
            {
                Console.WriteLine("Ошибка: строка пуста или null.");
                return;
            }
            if (string.IsNullOrEmpty(input))
            {
                Console.WriteLine("Ошибка: строка пуста или null.");
                return;
            }
            bool result = IsStringLongEnough(input, minLength);

            if (result)
                Console.WriteLine($"Строка {input} достаточно длинная.");
            else
                Console.WriteLine($"Строка {input} слишком короткая.");
        }
        static bool IsStringLongEnough(string str, int minLength)
        {
            return str.Length >= minLength;
        }
    }
}
