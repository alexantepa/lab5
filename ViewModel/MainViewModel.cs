using Shared;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net.NetworkInformation;

namespace ViewModel
{
    public class MainViewModel: ViewModelBase
    {
        private readonly IModel model;
        private BookDTO? selectedBook;
        private string searchAuthor = "";

        public ObservableCollection<BookDTO> Books { get; } = new();
        public ObservableCollection<GenreGroupDTO> GenreGroups { get; } = new();
        public BusketDTO Basket { get; private set; } = new();
        public bool IsGrouped { get; private set; }

        public BookDTO? SelectedBook
        {
            get => selectedBook;
            set
            {
                selectedBook = value;
                OnPropertyChanged();
                EditBookCommand.NotifyCanExecuteChanged();
                DeleteBookCommand.NotifyCanExecuteChanged();
                AddToBasketCommand.NotifyCanExecuteChanged();
            }
        }

        public string SearchAuthor
        {
            get => searchAuthor;
            set { searchAuthor = value; OnPropertyChanged(); }
        }

        public RelayCommand AddBookCommand { get; }
        public RelayCommand EditBookCommand { get; }
        public RelayCommand DeleteBookCommand { get; }
        public RelayCommand AddToBasketCommand { get; }
        public RelayCommand SortByPriceCommand { get; }
        public RelayCommand FindCommand { get; }
        public RelayCommand ShowAllCommand { get; }
        public RelayCommand GroupByGenreCommand { get; }
        public RelayCommand ShowBasketCommand { get; }
        public RelayCommand ClearBasketCommand { get; }

        public event Action<BookDTO?>? EditRequested;
        public event Action<BusketDTO>? BasketRequested;
        public event Action<string>? GroupResultRequested;

        public MainViewModel(IModel model)
        {
            this.model = model;
            AddBookCommand = new RelayCommand(() => EditRequested?.Invoke(null));
            EditBookCommand = new RelayCommand(() => EditRequested?.Invoke(SelectedBook?.Copy()), () => SelectedBook != null);
            DeleteBookCommand = new RelayCommand(DeleteSelectedBook, () => SelectedBook != null);
            AddToBasketCommand = new RelayCommand(AddToBasket, () => SelectedBook != null);
            SortByPriceCommand = new RelayCommand(() => model.SortByPrice());
            FindCommand = new RelayCommand(FindBooks);
            ShowAllCommand = new RelayCommand(LoadBooks);
            GroupByGenreCommand = new RelayCommand(LoadGroups);
            ShowBasketCommand = new RelayCommand(() => BasketRequested?.Invoke(model.GetBasket()));
            ClearBasketCommand = new RelayCommand(() => model.ClearBasket());


            model.BooksChanged += OnBooksChanged;
            model.BasketChanged += OnBasketChanged;
            LoadBooks();
            OnBasketChanged(model.GetBasket());
        }

        private void OnBooksChanged(IReadOnlyList<BookDTO> books)
        {
            Books.Clear();
            foreach (BookDTO book in books)
                Books.Add(book);
            OnPropertyChanged(nameof(IsGrouped));
        }

        private void LoadBooks() => OnBooksChanged(model.GetBooks());

        private void OnBasketChanged(BusketDTO basket)
        {
            Basket = basket;
            OnPropertyChanged(nameof(Basket));
        }

        private void DeleteSelectedBook()
        {
            if (SelectedBook != null)
            {
                model.DeleteBook(SelectedBook.Id);
                SelectedBook = null;
            }
        }

        private void AddToBasket()
        {
            if (SelectedBook != null)
            {
                model.AddToBasket(SelectedBook.Id);
                SelectedBook = null;
            }
        }

        private void FindBooks()
        {
            OnBooksChanged(model.FindByAuthor(SearchAuthor));
        }

        private void LoadGroups()
        {
            var groups = model.GroupByGenre();
            var result = new System.Text.StringBuilder();

            foreach (GenreGroupDTO group in groups)
            {
                result.AppendLine($"{group.Genre} ({group.Books.Count} шт.):");

                foreach (BookDTO book in group.Books)
                {
                    result.AppendLine($"{book.Title} — {book.Author}");
                }
            }

            if (groups.Count == 0)
            {
                result.AppendLine("Книги отсутствуют.");
            }

            GroupResultRequested?.Invoke(result.ToString());
        }
    }
}
