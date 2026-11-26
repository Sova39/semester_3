using System;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

double operand1 = 12.5;
double operand2 = 0; 

Console.WriteLine("=== Консольный калькулятор ===");
Console.WriteLine($"Первое число: {operand1}");
Console.WriteLine($"Второе число: {operand2}");
Console.WriteLine("--------------------------------");

Console.Write("Введите знак операции (+, -, *, /): ");

string sign = Console.ReadLine();

double result = 0;

bool isOperationSuccess = true;

switch (sign)
{
    case "+":
        result = operand1 + operand2;
        break;

    case "-":
        result = operand1 - operand2;
        break;

    case "*":
        result = operand1 * operand2;
        break;

    case "/":
        if (operand2 == 0)
        {
            Console.WriteLine("Ошибка: Деление на ноль невозможно!");
            isOperationSuccess = false; 
        }
        else
        {
            result = operand1 / operand2;
        }
        break;

    default:
        Console.WriteLine("Ошибка: Введен неверный знак операции.");
        isOperationSuccess = false;
        break;
}

if (isOperationSuccess)
{
    Console.WriteLine($"Результат: {operand1} {sign} {operand2} = {result}");
}

Console.WriteLine("\nНажмите любую клавишу для выхода...");
Console.ReadKey();
