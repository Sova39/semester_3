using System;

namespace Task2
{
    class Program
    {
        static void Main(string[] sender)
        {
            Console.Write("Введите число A: ");
            int a = int.Parse(Console.ReadLine());
            Console.Write("Введите число B (должно быть больше A): ");
            int b = int.Parse(Console.ReadLine());

            if (a >= b)
            {
                Console.WriteLine("Ошибка: Число A должно быть меньше B!");
                return;
            }

            Console.WriteLine("\n--- Часть 1: Сумма чисел между A и B ---");
            int sum = 0;
            for (int i = a + 1; i < b; i++)
            {
                sum += i;
            }
            Console.WriteLine($"Сумма всех чисел между {a} и {b} равна: {sum}");

            Console.WriteLine("\n--- Часть 2: Нечетные значения между A и B ---");
            Console.Write($"Нечетные числа между {a} и {b}: ");
            bool hasOdds = false;

            for (int i = a + 1; i < b; i++)
            {
                if (i % 2 != 0)
                {
                    Console.Write(i + " ");
                    hasOdds = true;
                }
            }

            if (!hasOdds)
            {
                Console.Write("нет нечетных чисел");
            }
            Console.WriteLine();
            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}
