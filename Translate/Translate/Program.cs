using System;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("Русско-английский переводчик (погода)");
Console.WriteLine("Введите слово на русском языке:");

string inputWord = Console.ReadLine();
if (string.IsNullOrWhiteSpace(inputWord))
{
    Console.WriteLine("Ошибка: строка ввода пуста");
}
else
{
    inputWord = inputWord.Trim().ToLower();
    inputWord = inputWord.Trim().ToLower();
    string translation = null;

    switch (inputWord)
    {
        case "погода":
            translation = "weather";
            break;
        case "дождь":
            translation = "rain";
            break;
        case "солнце":
            translation = "sun";
            break;
        case "снег":
            translation = "snow";
            break;
        case "ветер":
            translation = "wind";
            break;
        case "облако":
            translation = "cloud";
            break;
        case "туман":
            translation = "fog";
            break;
        case "гроза":
            translation = "thunderstorm";
            break;
        case "тепло":
            translation = "warm";
            break;
        case "холодно":
            translation = "cold";
            break;
        default:
            translation = null; 
            break;
    }

    if (translation != null)
    {
        Console.WriteLine($"Перевод на английский: {translation}");
    }
    else
    {
        Console.WriteLine("сообщение: такого слова нет.");
    }

Console.ReadKey();
}