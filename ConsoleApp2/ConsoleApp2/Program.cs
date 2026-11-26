using System;

namespace AverageCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            int num1 = 5;
            int num2 = 6;
            int num3 = 6;

            double average = (num1 + num2 + num3) / 3.0;

            Console.WriteLine($"Три числа: {num1}, {num2}, {num3}");
            Console.WriteLine($"Среднее арифметическое: {average}");

        }
    }
}
