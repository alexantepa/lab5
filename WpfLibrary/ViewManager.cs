using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ViewModel;

namespace WpfLibrary
{
    public class ViewManager
    {
        private readonly Dictionary<ViewModelBase, ViewBase> openedViews = new();
        private MainWindow? mainWindow;

        public void Show(ViewModelBase viewModel)
        {
            if (openedViews.ContainsKey(viewModel)) return;

            ViewBase view;
            bool modal = false;

            if (viewModel is MainViewModel)
            {
                mainWindow = new MainWindow();
                view = mainWindow;
            }
            else if (viewModel is BookEditViewModel)
            {
                view = new BookEditWindow();
                modal = true;
            }
            else if (viewModel is ResultViewModel)
            {
                view = new ResultWindow();
                modal = true;
            }
            else if (viewModel is BasketViewModel)
            {
                view = new ResultWindow();
                modal = true;
            }
            else
            {
                throw new InvalidOperationException("Для этой ViewModel не зарегистрировано представление.");
            }

            openedViews.Add(viewModel, view);
            view.Attach(viewModel);
            view.Closed += (_, _) =>
            {
                openedViews.Remove(viewModel);
            };

            if (viewModel is not MainViewModel && mainWindow != null)
                view.Owner = mainWindow;

            if (modal) view.ShowDialog();
            else view.Show();
        }
    }
}
