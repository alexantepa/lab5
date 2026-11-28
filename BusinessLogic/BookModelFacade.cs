using Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace Book.BusinessLogic
{
    public class BookModelFacade: IModel
    {
        private readonly ILogic logic;

        public event Action<IReadOnlyList<BookDTO>> BooksChanged;

        public event Action<BusketDTO> BasketChanged;


        public BookModelFacade(ILogic logic)
        {
            this.logic = logic;
        }

        public IReadOnlyList<BookDTO> GetBooks()
        {
            return logic.GetSortedBooks().Select(ToDto).ToList();
        }

        public BookDTO GetBookById(int id)
        {
            var book = logic.GetBooks().FirstOrDefault(b => b.Id == id);

            if (book == null)
                return null;

            return ToDto(book);
        }

        public void AddBook(BookDTO book)
        {
            logic.CreatBook(
                book.Title,
                book.Author,
                book.Genre,
                book.Price
            );

            OnBooksChanged();
        }

        public void UpdateBook(BookDTO book)
        {
            logic.UpdateBook(
                book.Id,
                book.Title,
                book.Author,
                book.Genre,
                book.Price
            );

            OnBooksChanged();
        }

        public void DeleteBook(int id)
        {
            logic.DeleteBook(id);

            OnBooksChanged();
        }

        public IReadOnlyList<BookDTO> FindByAuthor(string author)
        {
            return logic.FindByAuthor(author).Select(ToDto).ToList();
        }

        public IReadOnlyList<GenreGroupDTO> GroupByGenre()
        {
            return logic.GroupByGenre()
                .Select(group => new GenreGroupDTO
                {
                    Genre = group.Key,

                    Books = group.Value.Select(ToDto).ToList()
                }).ToList();
        }

        public void SortByPrice()
        {
            logic.SortByPrice();

            OnBooksChanged();
        }

        public void AddToBasket(int bookId)
        {
            var book = logic.GetBooks().FirstOrDefault(b => b.Id == bookId);

            if (book == null)
                throw new InvalidOperationException(
                    "Книга не найдена"
                );

            logic.Add(book);

            OnBasketChanged();
        }

        public void ClearBasket()
        {
            logic.Clear();

            OnBasketChanged();
        }

        public BusketDTO GetBasket()
        {
            return new BusketDTO
            {
                Books = logic.GetBusket().Select(ToDto).ToList(),

                TotalPrice = logic.GetSum()
            };
        }

        private static BookDTO ToDto(Book.model.Book book)
        {
            return new BookDTO
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                Genre = book.Genre,
                Price = book.Price
            };
        }

        private void OnBooksChanged()
        {
            BooksChanged?.Invoke(GetBooks());
        }

        private void OnBasketChanged()
        {
            BasketChanged?.Invoke(GetBasket());
        }
    }
}
