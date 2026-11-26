using System;

namespace FigureApp
{
    // Класс, описывающий точку в двумерном пространстве
    class Point
    {
        private int x;
        private int y;
        private string name;

        // Конструктор инициализирует поля значениями аргументов
        public Point(int x, int y, string name)
        {
            this.x = x;
            this.y = y;
            this.name = name;
        }

        // Свойства с одним методом доступа get для чтения полей
        public int X => x;
        public int Y => y;
        public string Name => name;
    }

    // Класс, описывающий геометрическую фигуру (многоугольник)
    class Figure
    {
        private Point[] points;

        // Конструктор для 3-х точек (треугольник)
        public Figure(Point p1, Point p2, Point p3)
        {
            points = new Point[] { p1, p2, p3 };
        }

        // Конструктор для 4-х точек (четырехугольник)
        public Figure(Point p1, Point p2, Point p3, Point p4)
        {
            points = new Point[] { p1, p2, p3, p4 };
        }

        // Конструктор для 5-ти точек (пятиугольник)
        public Figure(Point p1, Point p2, Point p3, Point p4, Point p5)
        {
            points = new Point[] { p1, p2, p3, p4, p5 };
        }

        // Метод для расчета длины стороны между двумя точками
        public double LengthSide(Point A, Point B)
        {
            // Математическая формула расстояния: sqrt((x2-x1)^2 + (y2-y1)^2)
            return Math.Sqrt(Math.Pow(B.X - A.X, 2) + Math.Pow(B.Y - A.Y, 2));
        }

        // Метод для расчета и вывода названия и периметра фигуры
        public void PerimeterCalculator()
        {
            double perimeter = 0;

            // Считаем сумму сторон между последовательными точками
            for (int i = 0; i < points.Length; i++)
            {
                Point current = points[i];
                // Последняя точка соединяется с самой первой (points[0])
                Point next = points[(i + 1) % points.Length];

                perimeter += LengthSide(current, next);
            }

            // Определяем текстовое название фигуры на основе количества точек
            string figureName = points.Length switch
            {
                3 => "Треугольник",
                4 => "Четырехугольник",
                5 => "Пятиугольник",
                _ => "Многоугольник"
            };

            // Собираем полное имя фигуры из названий точек (например, ABC)
            string pointNames = "";
            foreach (var p in points)
            {
                pointNames += p.Name;
            }

            // Вывод информации на экран
            Console.WriteLine($"Название фигуры: {figureName} {pointNames}");
            Console.WriteLine($"Периметр фигуры: {perimeter:F2}"); // F2 округляет до 2 знаков после запятой
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Создаем тестовые точки для треугольника
            Point a = new Point(0, 0, "A");
            Point b = new Point(0, 3, "B");
            Point c = new Point(4, 0, "C");

            // Создаем фигуру из 3-х точек (сработает первый конструктор)
            Figure triangle = new Figure(a, b, c);

            // Выводим данные
            triangle.PerimeterCalculator();

            Console.WriteLine("\n-----------------------------\n");

            // Пример создания четырехугольника (квадрат со стороной 5)
            Point p1 = new Point(0, 0, "K");
            Point p2 = new Point(0, 5, "L");
            Point p3 = new Point(5, 5, "M");
            Point p4 = new Point(5, 0, "N");

            Figure quad = new Figure(p1, p2, p3, p4);
            quad.PerimeterCalculator();

            // Задержка экрана
            Console.WriteLine("\nНажмите любую клавишу для завершения...");
            Console.ReadKey();
        }
    }
}
