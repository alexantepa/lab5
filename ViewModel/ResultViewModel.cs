using System;
using System.Collections.Generic;
using System.Text;

namespace ViewModel
{
    public class ResultViewModel: ViewModelBase
    {
        public string ResultText { get; }
        public RelayCommand CloseCommand { get; }

        public ResultViewModel(string resultText)
        {
            ResultText = resultText;
            CloseCommand = new RelayCommand(RequestClose);
        }
    }
}
