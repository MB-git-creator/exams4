namespace LibrarySystem
{
    class Library : ILibrary
    {
        private List<Book> books = new List<Book>();

        public void AddBook(Book book)
        {
            try
            {
                books.Add(book);
                Console.WriteLine("Книга добавлена.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
            }
        }

        public void DisplayBooks()
        {
            try
            {
                if (books.Count == 0)
                {
                    Console.WriteLine("Библиотека пуста.");
                    return;
                }

                foreach (Book b in books)
                {
                    Console.WriteLine("ID: " + b.Id + ", Название: " + b.Title + ", Автор: " + b.Author);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
            }
        }

        public void UpdateBook(int id, string newTitle, string newAuthor)
        {
            try
            {
                Book found = null;
                foreach (Book b in books)
                {
                    if (b.Id == id)
                    {
                        found = b;
                        break;
                    }
                }

                if (found == null)
                {
                    Console.WriteLine("Книга не найдена.");
                    return;
                }

                found.Title = newTitle;
                found.Author = newAuthor;
                Console.WriteLine("Книга обновлена.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
            }
        }

        public void DeleteBook(int id)
        {
            try
            {
                Book found = null;
                foreach (Book b in books)
                {
                    if (b.Id == id)
                    {
                        found = b;
                        break;
                    }
                }

                if (found == null)
                {
                    Console.WriteLine("Книга не найдена.");
                    return;
                }

                books.Remove(found);
                Console.WriteLine("Книга удалена.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
            }
        }

        public Book SearchByTitle(string title)
        {
            try
            {
                foreach (Book b in books)
                {
                    if (b.Title.ToLower() == title.ToLower())
                    {
                        return b;
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
                return null;
            }
        }

        public List<Book> SearchByAuthor(string author)
        {
            try
            {
                List<Book> result = new List<Book>();
                foreach (Book b in books)
                {
                    if (b.Author.ToLower() == author.ToLower())
                    {
                        result.Add(b);
                    }
                }
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
                return new List<Book>();
            }
        }
    }
}