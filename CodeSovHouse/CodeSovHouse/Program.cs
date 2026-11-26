using System;

class Program
{
    static void Main()
    {
        int count = 0;

        Console.WriteLine("Список уникальных троек:");

        for (int i = 0; i <= 9; i++)
        {
            for (int j = i + 1; j <= 9; j++)
            {
                for (int k = j + 1; k <= 9; k++)
                {
                    Console.Write($"[{i}, {j}, {k}] ");
                    count++;
                }
            }
            Console.WriteLine();
        }
        Console.WriteLine($"\nВсего найдено троек: {count}");
    }
}
