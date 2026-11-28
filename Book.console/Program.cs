using Shared;

namespace Book.console
{
    public class ConsoleApp: IView
    {
        public event Action AddBookEv;
        public event Action<int> EditBookEv;
        public event Action<int> DeleteBookEv;
        public event Action<string> BookFindByAuthorEv;
        public event Action GroupByGenreEv;
        public event Action SortByPriceEv;
        public event Action<int> AddToBasketEv;
        public event Action ShowBasketEv;
        public event Action ClearBasketEv;
        public event Action ShowBooksEv;

        public void Run()
        {

            PrintMenu();
            int choice = int.Parse(Console.ReadLine());
            while (choice != 0)
            {
                switch (choice)
                {
                    case 1:
                        AddBookEv.Invoke();
                        break;
                    case 2:
                        ShowBooksEv?.Invoke();
                        break;
                    case 3:
                        int editId = int.Parse(Console.ReadLine());
                        EditBookEv?.Invoke(editId);
                        break;
                    case 4:
                        int deleteId = int.Parse(Console.ReadLine());
                        DeleteBookEv.Invoke(deleteId);
                        break;
                    case 5:
                        GroupByGenreEv.Invoke();
                        break;
                    case 6:
                        Console.Write("Введите автора: ");
                        string author = Console.ReadLine() ?? "";
                        BookFindByAuthorEv.Invoke(author);
                        break;
                    case 7:
                        SortByPriceEv.Invoke();
                        break;
                    case 8:
                        int basketId = int.Parse(Console.ReadLine());
                        AddToBasketEv?.Invoke(basketId);
                        break;
                    case 9:
                        ClearBasketEv.Invoke();
                        Console.WriteLine("Корзина отчищена");
                        break;
                    case 10:
                        ShowBasketEv.Invoke();
                        break;
                    default:
                        Console.WriteLine("Неверный выбор. Попробуйте снова.");
                        break;
                }
                Console.ReadKey();
                PrintMenu();
                choice = int.Parse(Console.ReadLine());
            }
            static void PrintMenu()
            {
                Console.Clear();
                Console.WriteLine("------Меню------");
                Console.WriteLine("1. Добавить книгу");
                Console.WriteLine("2. Показать все книги");
                Console.WriteLine("3. Изменить книгу");
                Console.WriteLine("4. Удалить книгу");
                Console.WriteLine("5. Группировка по жанру");
                Console.WriteLine("6. Поиск по автору");
                Console.WriteLine("7. Соротировка по цене");
                Console.WriteLine("8. Добавить в корзину");
                Console.WriteLine("9. Очистить корзину");
                Console.WriteLine("10. Посмотреть корзину");

                Console.WriteLine("0. Выход");
                Console.Write("Ваш выбор: ");
            }
        }

        public BookDTO ShowBookDialog(BookDTO? book)
        {
            Console.WriteLine(book == null
                ? "ДОБАВЛЕНИЕ КНИГИ"
                : "ИЗМЕНЕНИЕ КНИГИ");

            Console.WriteLine();

            Console.Write("Название: ");
            string title = Console.ReadLine() ?? "";

            Console.Write("Автор: ");
            string author = Console.ReadLine() ?? "";

            Console.Write("Жанр: ");
            string genre = Console.ReadLine() ?? "";

            int price = int.Parse(Console.ReadLine() ?? "0");

            return new BookDTO
            {
                Id = book?.Id ?? 0,
                Title = title,
                Author = author,
                Genre = genre,
                Price = price
            };
        }

        public void DisplayBooks(IReadOnlyList<BookDTO> books)
        {
            Console.WriteLine("СПИСОК КНИГ");
            Console.WriteLine("--------------------------------");

            if (books.Count == 0)
            {
                Console.WriteLine("Книги не найдены.");
                return;
            }

            foreach (var book in books)
            {
                Console.WriteLine(
                    $"ID: {book.Id} | " +
                    $"Название: {book.Title} | " +
                    $"Автор: {book.Author} | " +
                    $"Жанр: {book.Genre} | " +
                    $"Цена: {book.Price} руб."
                );
            }
        }

        public void DisplayGroups(IReadOnlyList<GenreGroupDTO> groups)
        {
            Console.WriteLine("ГРУППИРОВКА ПО ЖАНРАМ");
            Console.WriteLine("--------------------------------");

            foreach (var group in groups)
            {
                Console.WriteLine();
                Console.WriteLine($"Жанр: {group.Genre}");

                foreach (var book in group.Books)
                {
                    Console.WriteLine(
                        $"  {book.Title} — {book.Author}"
                    );
                }
            }
        }

        public void DisplayBasket(BusketDTO basket)
        {
            Console.WriteLine("КОРЗИНА");
            Console.WriteLine("--------------------------------");

            if (basket.Books.Count == 0)
            {
                Console.WriteLine("Корзина пуста.");
                return;
            }

            foreach (var book in basket.Books)
            {
                Console.WriteLine(
                    $"{book.Title} — {book.Author}: {book.Price} руб."
                );
            }

            Console.WriteLine("--------------------------------");
            Console.WriteLine($"ИТОГО: {basket.TotalPrice} руб.");
        }

        public void UpdateBasket(BusketDTO basket)
        {
        }

        public void ShowMessage(string message)
        {
            Console.WriteLine(message);
        }
    }
}
