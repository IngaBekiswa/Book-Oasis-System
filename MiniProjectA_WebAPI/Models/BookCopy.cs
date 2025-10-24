namespace MiniProjectA_WebAPI.Models
{
    public class BookCopy
    {
        public int BookCopyId { get; set; }

        public int BookId { get; set; }
        public Book? Book { get; set; }

        public int copyNumber { get; set; }
        public bool AvailabityStatus { get; set; }
        public string? Condition { get; set; } //New, Good, Damaged

        public ICollection<Reservation>? Reservations { get; set; }
        public ICollection<Loan>? Loans { get; set; }
        public ICollection<Fine>? Fines { get; set; }

    }
}
