using System;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== Проверка попадания числа в промежуток ===");
Console.Write("Введите число от 0 до 100: ");

string input = Console.ReadLine();

if (int.TryParse(input, out int number))
{
    if (number >= 0 && number <= 14)
    {
        Console.WriteLine($"Число {number} попадает в числовой промежуток [0 - 14].");
    }
    else if (number >= 15 && number <= 35)
    {
        Console.WriteLine($"Число {number} попадает в числовой промежуток [15 - 35].");
    }
    else if (number >= 36 && number <= 50)
    {
        Console.WriteLine($"Число {number} попадает в числовой промежуток [36 - 50].");
    }
    else if (number >= 51 && number <= 100)
    {
        Console.WriteLine($"Число {number} попадает в числовой промежуток [50 - 100].");
    }
    else
    {
        Console.WriteLine($"Число {number} не входит ни в один из имеющихся промежутков (вне диапазона от 0 до 100).");
    }
}
else
{
    Console.WriteLine("Ошибка: Вы ввели не целое число.");
}

Console.WriteLine("\nНажмите любую клавишу для выхода...");
Console.ReadKey();
