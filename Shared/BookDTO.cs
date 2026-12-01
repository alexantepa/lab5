using System.Collections.Specialized;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Shared
{
    public class BookDTO
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Author { get; set; } = "";
        public string Genre { get; set; } = "";
        public int Price { get; set; }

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
