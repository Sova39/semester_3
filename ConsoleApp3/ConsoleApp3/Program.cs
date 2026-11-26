using System;

namespace CircleAreaCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            const double pi = 3.141592653589793;

            double r = 5.0;

            double area = pi * r * r;

            Console.WriteLine($"Радиус круга (r) = {r}");
            Console.WriteLine($"Площадь круга (πR²) = {area}");

            Console.ReadKey();
        }
    }
}
