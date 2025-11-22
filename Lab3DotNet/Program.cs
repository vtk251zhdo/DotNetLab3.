using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lab3DotNet.Extensions;
using Lab3DotNet.Models;

namespace Lab3DotNet
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            ShowStringExtensions();
            ShowArrayExtensions();
            ShowExtendedDictionary();

            Console.WriteLine("\n Натисніть будь-яку клавішу для завершення!");

            Console.ReadKey();
        }

        static void ShowStringExtensions()
        {
            Console.WriteLine("Метод розширення для String\n");

            string text = "Привіт, це лабораторна номер 3 з вибіркового предмету .NET C#,";

            Console.WriteLine($"Початковий рядок: {text}");
            Console.WriteLine($"Інвертований рядок: {text.ReverseString()}");
            Console.WriteLine($"Кількість входжень символа 'і': {text.CountChar('і')}");
            Console.WriteLine();
        }

        static void ShowArrayExtensions()
        {
            Console.WriteLine("Метод розширення для Array\n");

            int[] numbers = { 1, 2, 3, 2, 3, 3, 4 };

            Console.WriteLine("Масив цілих чисел: " + string.Join(", ", numbers));
            Console.WriteLine("Скільки разів зустрічається число 3: " + numbers.CountValue(3));

            int[] uniqueNumbers = numbers.Unique();
            Console.WriteLine("Унікальні значення: " + string.Join(", ", uniqueNumbers));

            string[] words = { "apple", "orange", "apple", "banana", "orange" };
            Console.WriteLine("\nМасив рядків: " + string.Join(", ", words));
            Console.WriteLine("Скільки разів зустрічається 'apple': " + words.CountValue("apple"));

            string[] uniqueWords = words.Unique();
            Console.WriteLine("Унікальні слова: " + string.Join(", ", uniqueWords));

            Console.WriteLine();
        }

        static void ShowExtendedDictionary()
        {
            Console.WriteLine("Узагальнений клас ExtendedDictionary\n");

            ExtendedDictionary<int, string, double> products =
                new ExtendedDictionary<int, string, double>();

            products.Add(1, "Яблуко", 12.5);
            products.Add(2, "Апельсин", 8.3);
            products.Add(3, "Банан", 4.1);
            products.Add(4, "Груша", 10.2);
            products.Add(5, "Ківі", 18.7);
            products.Add(6, "Ананас", 35.0);
            products.Add(7, "Кавун", 7.9);
            products.Add(8, "Мандарин", 9.4);
            products.Add(9, "Персик", 14.6);
            products.Add(10, "Виноград", 11.3);

            Console.WriteLine($"Кількість елементів у словнику: {products.Count}");

            Console.WriteLine("\nВивід усіх елементів:");
            foreach (var elem in products)
            {
                Console.WriteLine(elem);
            }

            Console.WriteLine("\nПеревірка наявності ключа 2: " + products.Key(2));
            Console.WriteLine("Перевірка наявності значення1 'Банан': " + products.Value1("Банан"));
            Console.WriteLine("Перевірка наявності значення2 8.3: " + products.Value2(8.3));

            Console.WriteLine("\nДоступ через індексатор [3]: ");
            var element3 = products[3];
            Console.WriteLine($"Ключ: {element3.Key}, товар: {element3.Value1}, ціна: {element3.Value2}");

            Console.WriteLine("\nВидаляємо елемент з ключем 1!");
            products.Remove(1);

            Console.WriteLine("Елементи після видалення: ");
            foreach (var elem in products)
            {
                Console.WriteLine(elem);
            }

            Console.WriteLine();
        }
    }
}
