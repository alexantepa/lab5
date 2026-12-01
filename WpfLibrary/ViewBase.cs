using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using ViewModel;

namespace WpfLibrary
{
    public abstract class ViewBase: Window
    {
        public void Attach(ViewModelBase viewModel)
        {
            DataContext = viewModel;
            viewModel.CloseRequested += Close;
        }
    }
}
