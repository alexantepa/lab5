using Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace ViewModel
{
    public class ViewModelManager
    {
        private readonly IModel model;
        public event Action<ViewModelBase>? ViewModelReady;

        public ViewModelManager(IModel model)
        {
            this.model = model;
        }

        public void Start()
        {
            MainViewModel main = new(model);

            main.EditRequested += OpenBookEditor;
            main.BasketRequested += OpenBasket;
            main.GroupResultRequested += OpenGroupResult;

            ViewModelReady?.Invoke(main);
        }

        private void OpenBookEditor(BookDTO? book)
        {
            BookEditViewModel editor = new(model, book);
            ViewModelReady?.Invoke(editor);
        }

        private void OpenBasket(BusketDTO basket)
        {
            BasketViewModel viewModel = new(model, basket);
            ViewModelReady?.Invoke(viewModel);
        }

        private void OpenGroupResult(string result)
        {
            ResultViewModel viewModel = new(result);
            ViewModelReady?.Invoke(viewModel);
        }
    }
}
