namespace MiniProjectA_WebAPI.Models
{
    public class Loan
    {
        public int LoanId { get; set; }

   //     public int BookCopyId { get; set; }
        public BookCopy? BookCopy { get; set; }  //added

         public int MemberId { get; set; }
        public Member? Member { get; set; }

     //   public int LibrarianId { get; set; }
        public Librarian? Librarian { get; set; }

        public int ReservationId { get; set; }  //Added
        public Reservation? Reservation { get; set; } //Added

     //    public Fine? Fine {  get; set; } /*For when the Loan is overdue???*/
        public DateTime? CheckOutDate { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? CheckInDate { get; set; }
    }
}
