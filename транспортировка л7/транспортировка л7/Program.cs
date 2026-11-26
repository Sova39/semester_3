using System;
using System.Numerics;

namespace DeliveryRoutesApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("=== Расчет вариантов маршрутов доставки ===");
            Console.Write("Введите количество клиентов (N): ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out int n))
            {
                if (n < 0)
                {
                    Console.WriteLine("Ошибка: Количество клиентов не может быть отрицательным.");
                }
                else
                {
                    // Вычисление факториала с помощью рекурсивного метода
                    BigInteger routesCount = CalculateFactorial(n);

                    Console.WriteLine($"\nКоличество возможных маршрутов для {n} клиентов: {routesCount}");
                }
            }
            else
            {
                Console.WriteLine("Ошибка: Некорректный ввод. Пожалуйста, введите целое число.");
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
        // Рекурсивный метод для расчета факториала (N!)
        static BigInteger CalculateFactorial(int number)
        {
            if (number == 0 || number == 1)
            {
                return 1;
            }
            return number * CalculateFactorial(number - 1);
        }
    }
}
