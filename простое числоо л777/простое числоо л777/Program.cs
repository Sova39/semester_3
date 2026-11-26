using System;

namespace NumberAnalysisApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== Анализатор чисел ===\n");
            Console.Write("Введите целое число для анализа: ");
            if (int.TryParse(Console.ReadLine(), out int number))
            {
                Console.WriteLine("\n--- Результаты анализа ---");

                //Проверка на знак числа
                CheckSign(number);
                //Проверка: простое число или нет
                CheckIfPrime(number);
                //Проверка делимости на 2, 5, 3, 6, 9
                CheckDivisibility(number);
            }
            else
            {
                Console.WriteLine("Ошибка: Введено не целое число.");
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
        static void CheckSign(int num)
        {
            if (num > 0)
                Console.WriteLine("1) Число является ПОЛОЖИТЕЛЬНЫМ.");
            else if (num < 0)
                Console.WriteLine("1) Число является ОТРИЦАТЕЛЬНЫМ.");
            else
                Console.WriteLine("1) Число является НУЛЕМ (не положительное и не отрицательное).");
        }
        static void CheckIfPrime(int num)
        {
            if (num <= 1)
            {
                Console.WriteLine("2) Число НЕ является простым (простые числа только > 1).");
                return;
            }
            int divisorsCount = 0;
            for (int i = 1; i <= num; i++)
            {
                if (num % i == 0)
                {
                    divisorsCount++;
                }
            }
            if (divisorsCount == 2)
                Console.WriteLine("2) Число является ПРОСТЫМ.");
            else
                Console.WriteLine($"2) Число НЕ является простым (найдено делителей: {divisorsCount}).");
        }
        static void CheckDivisibility(int num)
        {
            int[] dividers = { 2, 5, 3, 6, 9 };
            Console.Write("3) Делимость без остатка: ");

            bool hasDividers = false;

            foreach (int d in dividers)
            {
                if (num % d == 0)
                {
                    Console.Write($"{d} ");
                    hasDividers = true;
                }
            }

            if (!hasDividers)
                Console.Write("число не делится ни на одно из указанных чисел (2, 5, 3, 6, 9).");

            Console.WriteLine();
        }
    }
}