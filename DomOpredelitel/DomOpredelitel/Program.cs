using System;

class Program
{
    static void Main()
    {
        const int floorsHouse = 5;
        const int apartmentsFloor = 5;
        const int apartmentsHouse = floorsHouse * apartmentsFloor;

        Console.Write("Введите номер квартиры: ");
        if (int.TryParse(Console.ReadLine(), out int apartmentNumber) && apartmentNumber > 0)
        {
            int houseNumber = (apartmentNumber - 1) / apartmentsHouse + 1;
            int apartmentInHouse = (apartmentNumber - 1) % apartmentsHouse + 1;
            int floorNumber = (apartmentInHouse - 1) / apartmentsFloor + 1;

            Console.WriteLine($"Квартира №{apartmentNumber} находится в доме №{houseNumber} на {floorNumber} этаже.");
        }
        else
        {
            Console.WriteLine("Пожалуйста, введите корректный номер квартиры (целое число больше 0).");
        }
    }
}
