using System;

namespace Task3
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. ПРЯМОУГОЛЬНИК 
            Console.WriteLine("1. Прямоугольник:");
            int rectHeight = 5;
            int rectWidth = 10;

            for (int i = 0; i < rectHeight; i++)
            {
                for (int j = 0; j < rectWidth; j++)
                {
                    Console.Write("*");
                }
                Console.Write("\n");
            }

            Console.WriteLine("\n-----------------------\n");

            // 2. ПРЯМОУГОЛЬНЫЙ ТРЕУГОЛЬНИК
            Console.WriteLine("2. Прямоугольный треугольник:");
            int triangle = 10;

            for (int i = 1; i <= triangle; i++)
            {
                for (int j = 0; j < i; j++)
                {
                    Console.Write("*");
                }
                Console.Write("\n");
            }

            Console.WriteLine("\n-----------------------\n");

            // 3. РАВНОСТОРОННИЙ ТРЕУГОЛЬНИК 
            Console.WriteLine("3. Равносторонний треугольник:");
            int eqHeight = 10;

            for (int i = 0; i < eqHeight; i++)
            {
                for (int j = 0; j < eqHeight - i - 1; j++)
                {
                    Console.Write(" ");
                }
                for (int k = 0; k < (2 * i + 1); k++)
                {
                    Console.Write("*");
                }
                Console.Write("\n");
            }

            Console.WriteLine("\n-----------------------\n");

            // 4. РОМБ
            Console.WriteLine("4. Ромб:");
            int rombSize = 10;

            for (int i = 0; i < rombSize; i++)
            {
                for (int j = 0; j < rombSize - i - 1; j++)
                {
                    Console.Write(" ");
                }
                for (int k = 0; k < (2 * i + 1); k++)
                {
                    Console.Write("*");
                }
                Console.Write("\n");
            }

            for (int i = rombSize - 2; i >= 0; i--)
            {
                for (int j = 0; j < rombSize - i - 1; j++)
                {
                    Console.Write(" ");
                }
                for (int k = 0; k < (2 * i + 1); k++)
                {
                    Console.Write("*");
                }
                Console.Write("\n");
            }
            Console.ReadKey();
        }
    }
}