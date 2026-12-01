using Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace ViewModel
{
    public class BookEditViewModel: ViewModelBase
    {
        private readonly IModel model;
        private readonly bool isNew;
        private BookDTO editedBook;

        public BookDTO EditedBook
        {
            get => editedBook;
            set { editedBook = value; OnPropertyChanged(); }
        }

        public RelayCommand SaveCommand { get; }
        public RelayCommand CancelCommand { get; }

        public BookEditViewModel(IModel model, BookDTO? book)
        {
            this.model = model;
            isNew = book == null;
            editedBook = book?.Copy() ?? new BookDTO();
            SaveCommand = new RelayCommand(Save);
            CancelCommand = new RelayCommand(RequestClose);
        }

        private void Save()
        {
            if (string.IsNullOrWhiteSpace(EditedBook.Title) ||
                string.IsNullOrWhiteSpace(EditedBook.Author) ||
                string.IsNullOrWhiteSpace(EditedBook.Genre))
            {
                return;
            }

            if (EditedBook.Price < 0)
            {
                return;
            }

            // Передаём в бизнес-логику DTO со значениями из формы.
            if (isNew) model.AddBook(EditedBook.Copy());
            else model.UpdateBook(EditedBook.Copy());

            RequestClose();
        }
    }
}
