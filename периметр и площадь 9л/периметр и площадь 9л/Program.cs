using System;

namespace RectangleApp
{
    class Rectangle
    {
        private double side1;
        private double side2;

        public Rectangle(double side1, double side2)
        {
            this.side1 = side1;
            this.side2 = side2;
        }

        public double AreaCalculator()
        {
            return side1 * side2;
        }

        public double PerimeterCalculator()
        {
            return 2 * (side1 + side2);
        }

        public double Area
        {
            get
            {
                return AreaCalculator();
            }
        }

        public double Perimeter
        {
            get
            {
                return PerimeterCalculator();
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите длину первой стороны прямоугольника: ");
            double sideA = Math.Abs(double.Parse(Console.ReadLine()));

            Console.Write("Введите длину второй стороны прямоугольника: ");
            double sideB = Math.Abs(double.Parse(Console.ReadLine()));

            Rectangle rect = new Rectangle(sideA, sideB);

            Console.WriteLine($"\nПериметр прямоугольника: {rect.Perimeter}");
            Console.WriteLine($"Площадь прямоугольника: {rect.Area}");

            Console.WriteLine("\nНажмите любую клавишу для завершения работы...");
            Console.ReadKey();
        }
    }
}