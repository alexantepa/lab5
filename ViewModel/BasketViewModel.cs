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
            private set { basket = value; OnPropertyChanged(); } 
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
