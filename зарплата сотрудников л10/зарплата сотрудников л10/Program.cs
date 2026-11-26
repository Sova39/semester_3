using System;
using зарплата_сотрудников_л10;

namespace EmployeeApp
{
    class Program
    {
        Employee myEmployee = new Employee();
        myEmployee.start();
        static void Main(string[] args)
        {
            Console.Write("Введите фамилию сотрудника: ");
            string lName = Console.ReadLine();

            Console.Write("Введите имя сотрудника: ");
            string fName = Console.ReadLine();

            Employee emp = new Employee(lName, fName);

            Console.Write("Введите должность (Стажер, Разработчик, Менеджер, Директор): ");
            string pos = Console.ReadLine();

            Console.Write("Введите стаж работы (полных лет): ");
            int exp = int.Parse(Console.ReadLine());

            //вызываем метод расчета и вывода информации
            emp.CalculateSalaryAndTax(pos, exp);

            Console.WriteLine("\nНажмите любую клавишу для завершения работы...");
            Console.ReadKey();
        }
    }
}
