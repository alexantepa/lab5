using Shared;

namespace Book.winform
{
    public partial class Form1 : Form, IView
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

        public Form1()
        {
            InitializeComponent();
        }

        private BookDTO? GetSelectedBook()
        {
            return listBooks.CurrentRow.DataBoundItem as BookDTO;
        }

        private void addBut_Click(object sender, EventArgs e)
        {
            AddBookEv.Invoke();
        }

        private void updateBut_Click(object sender, EventArgs e)
        {
            var book = GetSelectedBook();

            if (book == null)
            {
                MessageBox.Show("Выберите книгу");
                return;
            }

            EditBookEv.Invoke(book.Id);
        }

        private void deleteBut_Click(object sender, EventArgs e)
        {
            var book = GetSelectedBook();

            if (book == null)
            {
                MessageBox.Show("Выберите книгу");
                return;
            }

            DeleteBookEv.Invoke(book.Id);
        }

        private void groupeBut_Click(object sender, EventArgs e)
        {
            GroupByGenreEv.Invoke();
        }

        private void searchAuthorBut_Click(object sender, EventArgs e)
        {
            string author = Microsoft.VisualBasic.Interaction.InputBox("Введите автора или ничего для всех:");

            BookFindByAuthorEv.Invoke(author);
        }

        private void sortByPrise_Click(object sender, EventArgs e)
        {
            SortByPriceEv.Invoke();
        }

        private void busketBut_Click(object sender, EventArgs e)
        {
            ShowBasketEv.Invoke();
        }

        private void clearBusketBut_Click(object sender, EventArgs e)
        {
            ClearBasketEv.Invoke();
        }

        private void listBooks_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            var book = listBooks.Rows[e.RowIndex].DataBoundItem as BookDTO;

            if (book == null)
                return;

            AddToBasketEv.Invoke(book.Id);
        }

        public void DisplayBooks(IReadOnlyList<BookDTO> books)
        {
            listBooks.DataSource = null;
            listBooks.DataSource = books.ToList();
        }

        public void DisplayGroups(IReadOnlyList<GenreGroupDTO> groups)
        {
            var lines = groups.Select(group =>$"{group.Genre} ({group.Books.Count} шт.):\r\n" +
                string.Join("\r\n", group.Books.Select(book =>$"{book.Title} — {book.Author}"))
            );

            string result = string.Join("\r\n", lines);

            new ResaultForm(result).ShowDialog(this);
        }

        public void DisplayBasket(BusketDTO busket)
        {
            new ResaultForm(busket).ShowDialog(this);
        }

        public void UpdateBasket(BusketDTO basket)
        {
            Text =
                $"Книжный магазин | Корзина: {basket.Books.Count} шт. | " +
                $"Итого: {basket.TotalPrice} рублей";
        }

        public BookDTO ShowBookDialog(BookDTO? book)
        {
            using var dialog = new addForm(book);

            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                return dialog.Result;
            }

            return null;
        }

        public void ShowMessage(string message)
        {
            MessageBox.Show(message);
        }

        private void closeBut_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void listBooks_CellMouseClick(
            object sender,
            DataGridViewCellMouseEventArgs e)
        {
        }
    }
}
