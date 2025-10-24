using MiniProjectA_WebAPI.Models;

namespace MiniProjectA_WebAPI.Dto
{
    public class ReservationDto
    {
        public int ReservationId { get; set; }
        public int BookCopyId { get; set; }
     //   //public BookCopy? BookCopy { get; set; }
        public int MemberId { get; set; }
        public string? BookName { get; set; } //Newly added

        // public Member? Member { get; set; }
        public DateTime? ReservationDate { get; set; }
        public DateTime? ExpiryDate { get; set; }

        public string? Status { get; set; } //"Active", "Collected", "Cancelled", "Expired"

        public string? MemberName { get; set; }
    }
}
