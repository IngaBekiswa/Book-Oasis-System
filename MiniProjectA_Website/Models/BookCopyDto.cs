namespace MiniProjectA_Website.Models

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
