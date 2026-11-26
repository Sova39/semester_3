using System;
using System.Collections.Generic;
using System.Text;

namespace зарплата_сотрудников_л10
{
    internal class Employee
    {
        //для хранения фамилии и имени сотрудника
        private string lastName;
        private string firstName;

        //конструктор, принимающий два строковых аргумента
        public Employee(string lastName, string firstName)
        {
            this.lastName = lastName;
            this.firstName = firstName;
        }

        //метод, рассчитывающий оклад и налоговый сбор
        public void CalculateSalaryAndTax(string position, int experience)
        {
            double baseSalary = 0; //начальная ставка

            //определяем базовый оклад в зависимости от должности
            switch (position.ToLower())
            {
                case "junior":
                case "стажер":
                    baseSalary = 500;
                    break;
                case "developer":
                case "разработчик":
                    baseSalary = 1200;
                    break;
                case "manager":
                case "менеджер":
                    baseSalary = 1500;
                    break;
                case "director":
                case "директор":
                    baseSalary = 3000;
                    break;
                default:
                    Console.WriteLine("Ошибка: Неизвестная должность. Рассчитан минимальный оклад.");
                    baseSalary = 400;
                    break;
            }

            //добавляем надбавку в зависимости от стажа работы
            double experienceBonus = 0;
            if (experience >= 1 && experience < 3)
            {
                experienceBonus = baseSalary * 0.10; // +10% к окладу
            }
            else if (experience >= 3 && experience < 5)
            {
                experienceBonus = baseSalary * 0.25; // +25% к окладу
            }
            else if (experience >= 5)
            {
                experienceBonus = baseSalary * 0.50; // +50% к окладу
            }

            //итоговый оклад до вычета налогов
            double totalSalary = baseSalary + experienceBonus;

            //налоговый сбор
            double taxRate = 0.195;
            double taxAmount = totalSalary * taxRate;

            Console.WriteLine("\n========================================");
            Console.WriteLine("        ИНФОРМАЦИЯ О СОТРУДНИКЕ         ");
            Console.WriteLine("========================================");
            Console.WriteLine($"Фамилия:           {lastName}");
            Console.WriteLine($"Имя:               {firstName}");
            Console.WriteLine($"Должность:         {position}");
            Console.WriteLine($"Стаж работы:       {experience} лет/года");
            Console.WriteLine($"Начисленный оклад: {totalSalary:F2} USD");
            Console.WriteLine($"Налоговый сбор:    {taxAmount:F2} USD");
            Console.WriteLine($"На руки (чистыми): {(totalSalary - taxAmount):F2} USD");
            Console.WriteLine("========================================");
        }
    }

}
