using System;

namespace CalculatorConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("=== Консольный калькулятор (Аналог задания 4) ===\n");
            Console.Write("Введите первую строку / число (textBox1): ");
            string input1 = Console.ReadLine();
            Console.Write("Введите вторую строку / число (textBox2): ");
            string input2 = Console.ReadLine();

            Console.WriteLine("\nВыберите тип операции:");
            Console.WriteLine("1 — Остаток от деления (%)");
            Console.WriteLine("2 — Возведение в степень (Pow)");
            Console.WriteLine("3 — Конкатенация (Склеивание строк)");
            Console.WriteLine("4 — Деление (/)");
            Console.Write("Введите номер операции (1-4): ");
            string choice = Console.ReadLine();

            Console.WriteLine("\n=== Результат (textBox3) ===");

            if (choice == "3")
            {
                string resultStr = input1 + input2;
                Console.WriteLine($"Результат конкатенации: {resultStr}");
            }
            else
            {
                if (double.TryParse(input1, out double num1) && double.TryParse(input2, out double num2))
                {
                    switch (choice)
                    {
                        case "1":
                            if (num2 == 0)
                                Console.WriteLine("Ошибка: Деление на ноль невозможно!");
                            else
                                Console.WriteLine($"Остаток от деления: {num1 % num2}");
                            break;

                        case "2":
                            Console.WriteLine($"Результат возведения в степень: {Math.Pow(num1, num2)}");
                            break;

                        case "4":
                            if (num2 == 0)
                                Console.WriteLine("Ошибка: Деление на ноль невозможно!");
                            else
                                Console.WriteLine($"Результат деления: {num1 / num2}");
                            break;

                        default:
                            Console.WriteLine("Ошибка: Выбран несуществующий номер операции.");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Ошибка: Для этой операции необходимо ввести корректные числа!");
                }
            }
            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}
