using System;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== Проверка числа на степень двойки ===");
Console.Write("Введите целое положительное число: ");

string input = Console.ReadLine();

if (int.TryParse(input, out int number))
{
    if (number > 0)
    {
        if ((number & (number - 1)) == 0)
        {
            Console.WriteLine($"Да, число {number} является степенью двойки.");
        }
        else
        {
            Console.WriteLine($"Нет, число {number} НЕ является степенью двойки.");
        }
    }
    else
    {
        Console.WriteLine("Ошибка: Число должно быть больше нуля.");
    }
}
else
{
    Console.WriteLine("Ошибка: Вы ввели не целое число.");
}

Console.ReadKey();
