using System;

namespace CylinderCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            double R = 5.0;
            double h = 10.0;

            double V = Math.PI * Math.Pow(R, 2) * h;

            double S = 2 * Math.PI * R * (R + h);

            Console.WriteLine($"--- Исходные данные цилиндра ---");
            Console.WriteLine($"Радиус (R): {R}");
            Console.WriteLine($"Высота (h): {h}\n");

            Console.WriteLine($"--- Результаты расчетов ---");
            Console.WriteLine($"Объем цилиндра (V): {Math.Round(V, 2)}");
            Console.WriteLine($"Площадь поверхности (S): {Math.Round(S, 2)}");

        }
    }
}
