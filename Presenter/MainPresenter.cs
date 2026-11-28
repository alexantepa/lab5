using Shared;

namespace Presenter
{
    public class MainPresenter
    {
        private readonly IView view;
        private readonly IModel model;

        public MainPresenter(IView view, IModel model)
        {
            this.view = view;
            this.model = model;

            view.AddBookEv += AddBook;
            view.EditBookEv += EditBook;
            view.DeleteBookEv += DeleteBook;
            view.BookFindByAuthorEv += BookFindByAuthor;
            view.GroupByGenreEv += GroupByGenre;
            view.SortByPriceEv += SortByPrice;
            view.AddToBasketEv += AddToBasket;
            view.ShowBasketEv += ShowBasket;
            view.ClearBasketEv += ClearBasket;
            view.ShowBooksEv += ShowBooks;

            model.BooksChanged += BooksChanged;
            model.BasketChanged += BasketChanged;
        }

        public void Run()
        {
            view.DisplayBooks(model.GetBooks());
            view.UpdateBasket(model.GetBasket());
        }

        private void AddBook()
        {
            BookDTO book = view.ShowBookDialog(null);

            if (book != null)
            {
                model.AddBook(book);
            }
        }

        private void EditBook(int bookId)
        {
            BookDTO book = model.GetBookById(bookId);

            BookDTO updatedBook = view.ShowBookDialog(book);

            if (updatedBook != null)
            {
                updatedBook.Id = bookId;
                model.UpdateBook(updatedBook);
            }
        }

        private void DeleteBook(int bookId)
        {
            model.DeleteBook(bookId);
        }

        private void BookFindByAuthor(string author)
        {
            var books = model.FindByAuthor(author);
            view.DisplayBooks(books);
        }

        private void GroupByGenre()
        {
            var groups = model.GroupByGenre();
            view.DisplayGroups(groups);
        }

        private void SortByPrice()
        {
            model.SortByPrice();
        }

        private void AddToBasket(int id)
        {
            model.AddToBasket(id);
            view.ShowMessage("Книга добавлена в корзину");
        }

        private void ShowBasket()
        {
            var basket = model.GetBasket();
            view.DisplayBasket(basket);
        }

        private void ClearBasket()
        {
            model.ClearBasket();
        }

        private void BooksChanged(IReadOnlyList<BookDTO> books)
        {
            view.DisplayBooks(books);
        }

        private void BasketChanged(BusketDTO basket)
        {
            view.UpdateBasket(basket);
        }

        private void ShowBooks()
        {
            var books = model.GetBooks();
            view.DisplayBooks(books);
        }
    }
}
