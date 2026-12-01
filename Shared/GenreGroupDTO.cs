using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace Shared
{
    public class GenreGroupDTO
    {
        public string Genre { get; set; } = "";
        public IReadOnlyList<BookDTO> Books { get; set; } = new List<BookDTO>();

    }
}
