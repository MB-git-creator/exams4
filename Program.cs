namespace LibrarySystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Library library = new Library();
            int nextId = 1;

            while (true)
            {
                Console.WriteLine("1. Добавить книгу");
                Console.WriteLine("2. Показать все книги");
                Console.WriteLine("3. Обновить книгу");
                Console.WriteLine("4. Удалить книгу");
                Console.WriteLine("5. Поиск по названию");
                Console.WriteLine("6. Поиск по автору");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите: ");

                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    Console.Write("Название: ");
                    string title = Console.ReadLine();
                    Console.Write("Автор: ");
                    string author = Console.ReadLine();
                    library.AddBook(new Book(nextId++, title, author));
                }
                else if (choice == "2")
                {
                    library.DisplayBooks();
                }
                else if (choice == "3")
                {
                    Console.Write("ID книги: ");
                    int id = int.Parse(Console.ReadLine());
                    Console.Write("Новое название: ");
                    string title = Console.ReadLine();
                    Console.Write("Новый автор: ");
                    string author = Console.ReadLine();
                    library.UpdateBook(id, title, author);
                }
                else if (choice == "4")
                {
                    Console.Write("ID книги: ");
                    int id = int.Parse(Console.ReadLine());
                    library.DeleteBook(id);
                }
                else if (choice == "5")
                {
                    Console.Write("Название: ");
                    string title = Console.ReadLine();
                    Book found = library.SearchByTitle(title);
                    if (found != null)
                        Console.WriteLine("Найдена: ID: " + found.Id + ", Название: " + found.Title + ", Автор: " + found.Author);
                    else
                        Console.WriteLine("Книга не найдена.");
                }
                else if (choice == "6")
                {
                    Console.Write("Автор: ");
                    string author = Console.ReadLine();
                    List<Book> result = library.SearchByAuthor(author);
                    if (result.Count == 0)
                    {
                        Console.WriteLine("Книги не найдены.");
                    }
                    else
                    {
                        foreach (Book b in result)
                            Console.WriteLine("ID: " + b.Id + ", Название: " + b.Title + ", Автор: " + b.Author);
                    }
                }
                else if (choice == "0")
                {
                    Console.WriteLine("До свидания!");
                    break;
                }
                else
                {
                    Console.WriteLine("Неверный выбор.");
                }
            }
        }
    }
}