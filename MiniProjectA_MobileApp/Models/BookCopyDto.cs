using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniProjectA_MobileApp.Models
{
    public class BookCopyDto
    {
        public int BookCopyId { get; set; }

        public int BookId { get; set; }
        public BookDto Book { get; set; }
          
        public int? copyNumber { get; set; }
        public bool? AvailabityStatus { get; set; }
        public string Condition { get; set; } //New, Good, Damaged
   
    }
}
