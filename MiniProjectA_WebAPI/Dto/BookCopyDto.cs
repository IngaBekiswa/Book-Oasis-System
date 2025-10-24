using MiniProjectA_WebAPI.Models;

namespace MiniProjectA_WebAPI.Dto
{
    public class BookCopyDto
    {
        public int BookCopyId { get; set; }

        public int BookId { get; set; }
        public Book? Book { get; set; }

        public int? copyNumber { get; set; }
        public bool? AvailabityStatus { get; set; }
        public string? Condition { get; set; } //New, Good, Damaged
   
    }
}
