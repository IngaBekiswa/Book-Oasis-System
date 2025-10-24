using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniProjectA_MobileApp.Models

{
    public class BookDto
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public string Genre { get; set; }
        public string ISBN { get; set; }
        public string Author { get; set; }
        public DateTime? PublicationDate { get; set; }
        public string Edition { get; set; }
        public string Publisher { get; set; }
        public string Description { get; set; }

    //    public ICollection<BookAuthor> BookAuthors { get; set; } //Relationship
     //   public ICollection<BookCopy> BookCopies { get; set; } //Relationship
    }
}
