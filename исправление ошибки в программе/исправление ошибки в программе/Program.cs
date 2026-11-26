using System;
using System.Diagnostics; // Обязательно для работы Stopwatch

namespace Recursion
{
    class Program
    {
        static int Calculate(int a, int b)
        {
            if (a % b == 0)
                return b;
            else
                return Calculate(b, a % b);
        }

        static int Calculate2(int a, int b)
        {
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }

        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== Нахождение НОД и замер времени работы ===\n");

            int a = 150000000, b = 330000000;
            int iterations = 1000000; 

            Stopwatch stopwatch = new Stopwatch();

            int result1 = 0;
            stopwatch.Start();

            for (int i = 0; i < iterations; i++)
            {
                result1 = Calculate(a, b);
            }

            stopwatch.Stop();
            double recursiveMs = stopwatch.Elapsed.TotalMilliseconds;
            long recursiveTicks = stopwatch.ElapsedTicks;

            Console.WriteLine($"Вариант 1 (Рекурсия): НОД = {result1}");
            Console.WriteLine($"Время выполнения ({iterations} повторений): {recursiveMs} мс ({recursiveTicks} тиков)\n");


            stopwatch.Reset();
            int result2 = 0;
            stopwatch.Start();

            for (int i = 0; i < iterations; i++)
            {
                result2 = Calculate2(a, b);
            }

            stopwatch.Stop();
            double loopMs = stopwatch.Elapsed.TotalMilliseconds;
            long loopTicks = stopwatch.ElapsedTicks;

            Console.WriteLine($"Вариант 2 (Цикл):     НОД = {result2}");
            Console.WriteLine($"Время выполнения ({iterations} повторений): {loopMs} мс ({loopTicks} тиков)\n");

            Console.WriteLine("---------------------------------------------");
            if (loopTicks < recursiveTicks)
            {
                double speedup = (double)recursiveTicks / loopTicks;
                Console.WriteLine($"Результат: Вариант с циклом быстрее рекурсии в {speedup:F2} раз(а).");
            }
            else
            {
                Console.WriteLine("Результат: Скорость методов примерно одинакова на данном объеме данных.");
            }

            Console.ReadKey();
        }
    }
}
