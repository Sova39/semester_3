using System;

namespace BankCreditApp
{
    class Program
    {
        static decimal totalDebt = 700m;
        static decimal totalPaid = 0m;

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine($"Приветствуем в банковской системе! Начальная сумма долга: {totalDebt} грн.");
            Console.WriteLine("Вводите суммы платежей. Для выхода введите 'exit'.\n");

            while (totalPaid < totalDebt)
            {
                Console.Write("Введите сумму платежа (грн): ");
                string input = Console.ReadLine();

                if (input.ToLower() == "exit")
                    break;

                if (decimal.TryParse(input, out decimal payment))
                {
                    if (payment <= 0)
                    {
                        Console.WriteLine("Сумма платежа должна быть больше нуля.\n");
                        continue;
                    }

                    // Вызов метода для обработки платежа
                    ProcessPayment(payment);
                }
                else
                {
                    Console.WriteLine("Некорректный ввод. Пожалуйста, введите число.\n");
                }
            }

            Console.WriteLine("Программа завершена. Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
        static void ProcessPayment(decimal paymentAmount)
        {
            totalPaid += paymentAmount;

            decimal remainingDebt = totalDebt - totalPaid;
            decimal overpayment = 0m;

            // Если сумма платежей превысила долг
            if (remainingDebt < 0)
            {
                overpayment = Math.Abs(remainingDebt);
                remainingDebt = 0m;
            }

            Console.WriteLine("--- Состояние кредита ---");
            Console.WriteLine($"Внесено за текущий сеанс: {paymentAmount} грн.");
            Console.WriteLine($"Остаток задолженности: {remainingDebt} грн.");
            Console.WriteLine($"Сумма переплаты: {overpayment} грн.");

            if (remainingDebt == 0)
            {
                Console.WriteLine("Сообщение: Долг полностью погашен! Кредит закрыт.");
            }
            Console.WriteLine("-------------------------\n");
        }
    }
}
