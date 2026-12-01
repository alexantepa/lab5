using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace Shared
{
    public class GenreGroupDTO: INotifyPropertyChanged
    {
        public string Genre { get; set; } = "";
        public IReadOnlyList<BookDTO> Books { get; set; } = new List<BookDTO>();

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
