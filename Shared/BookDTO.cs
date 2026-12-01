using System.Collections.Specialized;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Shared
{
    public class BookDTO: INotifyPropertyChanged
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Author { get; set; } = "";
        public string Genre { get; set; } = "";
        public int Price { get; set; }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        public BookDTO Copy() => new()
        {
            Id = Id,
            Title = Title,
            Author = Author,
            Genre = Genre,
            Price = Price
        };
    }
}
