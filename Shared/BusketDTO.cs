using System;
using System.Collections.Generic;
using System.Text;

namespace Shared
{
    public class BusketDTO
    {
        public IReadOnlyList<BookDTO> Books { get; set; } = new List<BookDTO>();
        public int TotalPrice { get; set; }
    }
}
