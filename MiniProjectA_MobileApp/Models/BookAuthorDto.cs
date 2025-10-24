using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniProjectA_MobileApp.Models
{
    public class BookAuthorDto
    {
        public int BookId { get; set; }
        public int AuthorId { get; set; }
        public BookDto Book { get; set; }
        public AuthorDto Author { get; set; }
    }
}
