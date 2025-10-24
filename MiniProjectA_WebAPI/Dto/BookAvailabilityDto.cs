namespace MiniProjectA_WebAPI.Dto
{
    public class BookAvailabilityDto  //Could remove it in the future
    {
        public int BookId { get; set; }
        public string? Title { get; set; }
        public string? Genre { get; set; }
        public int AvailableBookCopies { get; set; }
    }
}
