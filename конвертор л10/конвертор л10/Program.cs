using System;

namespace CurrencyConverterApp
{
    class Converter
    {
        // Поля, хранящие курсы 3-х основных валют по отношению к гривне
        private double usdRate;
        private double eurRate;
        private double rubRate;

        // конструктор, принимающий три вещественных аргумента
        public Converter(double usd, double eur, double rub)
        {
            this.usdRate = usd;
            this.eurRate = eur;
            this.rubRate = rub;
        }

        // Метод для конвертации ИЗ гривны В выбранную валюту
        public void ConvertFromUah(double uahAmount, string targetCurrency)
        {
            double result = 0;
            switch (targetCurrency.ToLower())
            {
                case "usd":
                    result = uahAmount / usdRate;
                    Console.WriteLine($"{uahAmount} UAH = {result:F2} USD");
                    break;
                case "eur":
                    result = uahAmount / eurRate;
                    Console.WriteLine($"{uahAmount} UAH = {result:F2} EUR");
                    break;
                case "rub":
                    result = uahAmount / rubRate;
                    Console.WriteLine($"{uahAmount} UAH = {result:F2} RUB");
                    break;
                default:
                    Console.WriteLine("Ошибка: Неверно указана целевая валюта!");
                    break;
            }
        }

        // Метод для конвертации ИЗ выбранной валюты В гривну
        public void ConvertToUah(double foreignAmount, string sourceCurrency)
        {
            double result = 0;
            switch (sourceCurrency.ToLower())
            {
                case "usd":
                    result = foreignAmount * usdRate;
                    Console.WriteLine($"{foreignAmount} USD = {result:F2} UAH");
                    break;
                case "eur":
                    result = foreignAmount * eurRate;
                    Console.WriteLine($"{foreignAmount} EUR = {result:F2} UAH");
                    break;
                case "rub":
                    result = foreignAmount * rubRate;
                    Console.WriteLine($"{foreignAmount} RUB = {result:F2} UAH");
                    break;
                default:
                    Console.WriteLine("Ошибка: Неверно указана исходная валюта!");
                    break;
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // конвертер фиксированными курсами валют к гривне
            Converter converter = new Converter(41.5, 45.2, 0.43);

            Console.WriteLine("--- Меню конвертера валют ---");
            Console.WriteLine("1. Конвертировать из гривны (UAH) в валюту (USD, EUR, RUB)");
            Console.WriteLine("2. Конвертировать из валюты (USD, EUR, RUB) в гривну (UAH)");
            Console.Write("Выберите режим (1 или 2): ");
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                Console.Write("Введите сумму в гривнах (UAH): ");
                double amount = double.Parse(Console.ReadLine());

                Console.Write("Введите целевую валюту (USD, EUR, RUB): ");
                string currency = Console.ReadLine();

                Console.WriteLine("\nРезультат конвертации:");
                converter.ConvertFromUah(amount, currency);
            }
            else if (choice == "2")
            {
                Console.Write("Введите целевую валюту (USD, EUR, RUB), которую хотите обменять: ");
                string currency = Console.ReadLine();

                Console.Write($"Введите сумму в выбранной валюте ({currency.ToUpper()}): ");
                double amount = double.Parse(Console.ReadLine());

                Console.WriteLine("\nРезультат конвертации:");
                converter.ConvertToUah(amount, currency);
            }
            else
            {
                Console.WriteLine("Неверный выбор режима работы программы.");
            }
            Console.WriteLine("\nНажмите любую клавишу для завершения...");
            Console.ReadKey();
        }
    }
}
