using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace praktika8
{
    internal class zadanie4
    {
        static void Main(string[] args)
        {
            Console.Write("Введите строку: ");
            string input = Console.ReadLine();
            if (SplitIntoWords(input, out string firstWord, out int wordCount))
            {
                Console.WriteLine($"Первое слово: {firstWord}");
                Console.WriteLine($"Количество слов: {wordCount}");
            }
            else
            {
                Console.WriteLine("Ошибка: строка пуста или содержит только пробелы.");
            }
        }
        static bool SplitIntoWords(string str, out string firstWord, out int wordCount)
        {
            firstWord = null;
            wordCount = 0;
            if (string.IsNullOrWhiteSpace(str))
                return false;
            var parts = str.Split(' ');
            foreach (var part in parts)
            {
                if (!string.IsNullOrWhiteSpace(part))
                {
                    if (firstWord == null)
                        firstWord = part;
                    wordCount++;
                }
            }
            return wordCount > 0;
        }
    }
}
