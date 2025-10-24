using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniProjectA_MobileApp.Models
{
    public class LibrarianDto
    {
        public int LibrarianId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Role { get; set; } //Librarian or Manager
        public string Password { get; set; }
       // public ICollection<Report> Reports { get; set; }
       // public ICollection<Loan> Loans { get; set; }
    }
}
