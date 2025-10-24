namespace MiniProjectA_WebAPI.Models
{
    public class Book
    {
        public int BookId { get; set; }
        public string? Title { get; set; }
        public string? Genre { get; set; }
        public string? ISBN { get; set; }
        public string? Author { get; set; }
        public DateOnly? PublicationDate { get; set; }
        public string? Edition { get; set; }
        public string? Publisher { get; set; }
        public string? Description { get; set; }

        public ICollection<BookAuthor>? BookAuthors { get; set; } //Relationship
        public ICollection<BookCopy>? BookCopies { get; set; } //Relationship
    }
}
