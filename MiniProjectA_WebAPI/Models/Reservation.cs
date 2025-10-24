namespace MiniProjectA_WebAPI.Models
{
    public class Reservation
    {
        public int ReservationId { get; set; }
        public int BookCopyId { get; set; }
        public BookCopy? BookCopy { get; set; }
        public string? BookName { get; set; } //Newly added
        public int MemberId { get; set; }
        public Member? Member { get; set; }
        public DateTime? ReservationDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
  
        public string? Status { get; set; } //"Active", "Collected", "Cancelled", "Expired"
       // public string? MemberName { get; set; }
    }
}
