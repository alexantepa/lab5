using Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace ViewModel
{
    public class BasketViewModel: ViewModelBase
    {
        private readonly IModel model;
        private BusketDTO basket;
        public BusketDTO Basket 
        { 
            get => basket; 
            private set 
            { 
                basket = value; 
                OnPropertyChanged(nameof(Basket));
                OnPropertyChanged(nameof(ResultText));
            }

        }

        public string ResultText
        {
            get
            {
                StringBuilder result = new StringBuilder();

                foreach (BookDTO book in Basket.Books)
                {
                    result.AppendLine(
                        $"{book.Title} - {book.Author}. Цена: {book.Price} рублей.");
                }

                result.Append($"Итог: {Basket.TotalPrice} рублей");

                return result.ToString();
            }
        }

        public RelayCommand ClearCommand { get; }
        public RelayCommand CloseCommand { get; }

        public BasketViewModel(IModel model, BusketDTO basket)
        {
            this.model = model;
            this.basket = basket;

            ClearCommand = new RelayCommand(() => { model.ClearBasket(); Basket = model.GetBasket(); });
            CloseCommand = new RelayCommand(RequestClose);

            model.BasketChanged += OnBasketChanged;
        }

        private void OnBasketChanged(BusketDTO value) => Basket = value;
    }
}
