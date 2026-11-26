using System;

namespace CurrencyConverterApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== Конвертер валют ===\n");
            Console.Write("Введите сумму денег для конвертации: ");
            string sumInput = Console.ReadLine();
            sumInput = sumInput.Replace('.', ',');
            if (!decimal.TryParse(sumInput, out decimal amount) || amount < 0)
            {
                Console.WriteLine("Ошибка: Некорректная сумма. Введите положительное число.");
                FinalizeProgram();
                return;
            }
            Console.Write("Введите курс для конвертации (цена единицы целевой валюты): ");
            string rateInput = Console.ReadLine();
            rateInput = rateInput.Replace('.', ',');
            if (!decimal.TryParse(rateInput, out decimal exchangeRate) || exchangeRate <= 0)
            {
                Console.WriteLine("Ошибка: Некорректный курс. Курс должен быть больше нуля.");
                FinalizeProgram();
                return;
            }
            decimal result = amount * exchangeRate;

            Console.WriteLine("\n--- Результат конвертирования ---");
            Console.WriteLine($"Исходная сумма: {amount:F2}");
            Console.WriteLine($"Курс обмена: {exchangeRate:F4}");
            Console.WriteLine($"Итоговая сумма после конвертации: {result:F2}");

            FinalizeProgram();
        }
        static void FinalizeProgram()
        {
            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}
