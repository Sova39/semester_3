using System;

class Program
{
    static void Main()
    {
        // Раскомментируйте нужный метод для проверки
        //Task1();
        //Task2();
        Task3();

        Console.WriteLine("\nНажмите Enter, чтобы выйти...");
        Console.ReadLine();
    }

    static void Task1()
    {
        while (true)
        {
            Console.Write("Введите 1 число (или стоп): ");
            string input = Console.ReadLine();

            if (input.ToLower().Trim() == "стоп")
            {
                break;
            }

            // ИСПРАВЛЕНО: Для double нужно использовать Convert.ToDouble, а не ToInt32
            // Добавлена безопасная проверка на корректность ввода (double.TryParse)
            if (!double.TryParse(input, out double number1))
            {
                Console.WriteLine("Ошибка! Введено не число. Попробуйте снова.");
                continue;
            }

            Console.Write("Введите 2 число: ");
            string input2 = Console.ReadLine();

            if (!double.TryParse(input2, out double number2))
            {
                Console.WriteLine("Ошибка! Введено не число. Попробуйте снова.");
                continue;
            }

            Console.WriteLine("Первое число: " + number1);
            Console.WriteLine("Второе число: " + number2);

            Console.Write("Введите знак операции (+, -, *, /): ");
            string sign = Console.ReadLine().Trim();

            switch (sign)
            {
                case "+":
                    Console.WriteLine("Результат: " + (number1 + number2));
                    break;

                case "-":
                    Console.WriteLine("Результат: " + (number1 - number2));
                    break;

                case "*":
                    Console.WriteLine("Результат: " + (number1 * number2));
                    break;

                case "/":
                    if (number2 == 0)
                    {
                        Console.WriteLine("Ошибка! На ноль делить нельзя.");
                    }
                    else
                    {
                        Console.WriteLine("Результат: " + (number1 / number2));
                    }
                    break;

                default:
                    Console.WriteLine("Ошибка! Неверный знак операции.");
                    break;
            }

            Console.WriteLine("________________________________________________");
        }
    }

    static void Task2()
    {
        Console.Write("Введите целое число от 0 до 100: ");
        string input = Console.ReadLine();

        // Безопасная конвертация в целое число
        if (!int.TryParse(input, out int number))
        {
            Console.WriteLine("Ошибка: Вы ввели не целое число!");
            return;
        }

        if (number >= 0 && number <= 14)
        {
            Console.WriteLine("Число попадает в промежуток [0 - 14]");
        }
        else if (number >= 15 && number <= 35)
        {
            Console.WriteLine("Число попадает в промежуток [15 - 35]");
        }
        else if (number >= 36 && number <= 50)
        {
            Console.WriteLine("Число попадает в промежуток [36 - 50]");
        }
        else if (number >= 51 && number <= 100)
        {
            Console.WriteLine("Число попадает в промежуток [51 - 100]");
        }
        else
        {
            Console.WriteLine("Ошибка: Введенное число не входит ни в один из промежутков!");
        }
    }

    static void Task3()
    {
        Console.WriteLine("Русско-англ словарь из 10 слов");
        Console.WriteLine("Словарь знает слова: солнце, дождь, ветер, снег, туман, облако, тепло, холодно, гроза, град.");
        Console.WriteLine(new string('-', 50));
        Console.Write("Введите слово про погоду на русском языке: ");

        string russianWord = Console.ReadLine();
        // Защита от пустой строки
        if (russianWord == null) return;

        russianWord = russianWord.ToLower().Trim();

        switch (russianWord)
        {
            case "солнце": Console.WriteLine("sun"); break;
            case "дождь": Console.WriteLine("rain"); break;
            case "ветер": Console.WriteLine("wind"); break;
            case "снег": Console.WriteLine("snow"); break;
            case "туман": Console.WriteLine("fog"); break;
            case "облако": Console.WriteLine("cloud"); break;
            case "тепло": Console.WriteLine("warm"); break;
            case "холодно": Console.WriteLine("cold"); break;
            case "гроза": Console.WriteLine("storm"); break;
            case "град": Console.WriteLine("hail"); break;
            default: Console.WriteLine("Ошибка: Такого слова нет в словаре"); break;
        }
    }
}
