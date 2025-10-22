using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace praktika8
{
    internal class zadanie1
    {
        static void Main(string[] args)
        {
            Console.Write("Введите длину прямоугольника: ");
            if (!double.TryParse(Console.ReadLine(), out double length))
            {
                Console.WriteLine("Ошибка: введите корректное число.");
                return;
            }
            Console.Write("Введите ширину прямоугольника: ");
            if (!double.TryParse(Console.ReadLine(), out double width))
            {
                Console.WriteLine("Ошибка: введите корректное число.");
                return;
            }
            if (length <= 0 || width <= 0)
            {
                Console.WriteLine("Ошибка: длина и ширина должны быть положительными.");
                return;
            }
            double perimeter = CalculatePerimeter(length, width);
            Console.WriteLine($"Периметр прямоугольника: {perimeter:F2}");
        }
        static double CalculatePerimeter(double length, double width)
        {
            return 2 * (length + width);
        }
    }
}
