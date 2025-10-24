

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniProjectA_MobileApp.Models

{
    public class AuthorDto
    {
        public int AuthorId { get; set; }
        public string Name { get; set; }
      //  public ICollection<BookAuthor> BookAuthors { get; set; } //Relationship
    }
}
