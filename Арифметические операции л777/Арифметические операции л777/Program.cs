using System;

namespace ArithmeticMethodsApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== Арифметический калькулятор ===");
            Console.Write("Введите первое целое число: ");
            if (!int.TryParse(Console.ReadLine(), out int number1))
            {
                Console.WriteLine("Ошибка: Введено нецелое число.");
                return;
            }
            Console.Write("Введите знак операции (+, -, *, /): ");
            string operation = Console.ReadLine();
            Console.Write("Введите второе целое число: ");
            if (!int.TryParse(Console.ReadLine(), out int number2))
            {
                Console.WriteLine("Ошибка: Введено нецелое число.");
                return;
            }

            Console.WriteLine("\n--- Результат вычисления ---");
            switch (operation)
            {
                case "+":
                    Add(number1, number2);
                    break;
                case "-":
                    Sub(number1, number2);
                    break;
                case "*":
                    Mul(number1, number2);
                    break;
                case "/":
                    Div(number1, number2);
                    break;
                default:
                    Console.WriteLine($"Ошибка: Операция '{operation}' не поддерживается.");
                    break;
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
        static void Add(int a, int b)
        {
            int result = a + b;
            Console.WriteLine($"{a} + {b} = {result}");
        }
        static void Sub(int a, int b)
        {
            int result = a - b;
            Console.WriteLine($"{a} - {b} = {result}");
        }
        static void Mul(int a, int b)
        {
            int result = a * b;
            Console.WriteLine($"{a} * {b} = {result}");
        }
        static void Div(int a, int b)
        {
            if (b == 0)
            {
                Console.WriteLine("Ошибка: Деление на ноль невозможно!");
            }
            else
            {
                double result = (double)a / b;
                Console.WriteLine($"{a} / {b} = {result}");
            }
        }
    }
}
