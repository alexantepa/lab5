using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Shared;

namespace Book.winform
{
    public partial class addForm : Form
    {
        private readonly BookDTO Book;
        public BookDTO Result { get; private set; }        

        /// <summary>
        /// Создание формы для добавления новой книги
        /// </summary>
        /// <param name="logic">Экземпляр логики</param>
        public addForm(BookDTO book)
        {
            InitializeComponent();

            Book = book;

            if (book != null)
            {
                title.Text = book.Title;
                author.Text = book.Author;
                genre.Text = book.Genre;
                price.Text = book.Price.ToString();
            }

            save.Click += save_Click;
        }

        private void cancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;

            this.Close();
        }

        private void save_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(price.Text, out int p) || p < 0)
            {
                MessageBox.Show("Некорректная цена");
                return;
            }

            Result = new BookDTO
            {
                Id = Book?.Id ?? 0,
                Title = title.Text,
                Author = author.Text,
                Genre = genre.Text,
                Price = int.Parse(price.Text)
            };

            DialogResult = DialogResult.OK;

            Close();
        }
    }
}
