using System;

namespace BookApp
{
    class Title
    {
        private string text;

        public Title(string text)
        {
            this.text = text;
        }

        public void Show()
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine($"Название книги: {text}");
            Console.ResetColor();
        }
    }
    class Author
    {
        private string name;

        public Author(string name)
        {
            this.name = name;
        }

        public void Show()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Автор: {name}");
            Console.ResetColor();
        }
    }

    class Content
    {
        private string body;

        public Content(string body)
        {
            this.body = body;
        }

        public void Show()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Содержание:\n{body}");
            Console.ResetColor();
        }
    }

    class Book
    {
        private Title title;
        private Author author;
        private Content content;

        // Конструктор инициализирует составные части книги
        public Book(string titleText, string authorName, string contentBody)
        {
            this.title = new Title(titleText);
            this.author = new Author(authorName);
            this.content = new Content(contentBody);
        }

        // Метод Show вызывает методы Show() каждого из внутренних объектов
        public void Show()
        {
            title.Show();
            author.Show();
            content.Show();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // 1. Ввод данных от пользователя
            Console.Write("Введите название книги: ");
            string userTitle = Console.ReadLine();

            Console.Write("Введите имя автора: ");
            string userAuthor = Console.ReadLine();

            Console.Write("Введите краткое содержание: ");
            string userContent = Console.ReadLine();

            Console.WriteLine("\n--- Информация о книге ---");

            // 2. Создание объекта книги и вызов метода отображения
            Book myBook = new Book(userTitle, userAuthor, userContent);
            myBook.Show();

            // Задержка экрана
            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}