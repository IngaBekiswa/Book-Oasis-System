using System;

namespace MiniProjectA_Website.Models

{
    public class LoanDto
    {
        public int LoanId { get; set; }
        //  public int BookId { get; set; }
        //     public BookCopy BookCopy { get; set; }
           public int MemberId { get; set; }
        //     public Member Member { get; set; }
        //   public int LibrarianId { get; set; }
        //     public Librarian Librarian { get; set; }
        // public Fine Fine {  get; set; } /*For when the Loan is overdue???*/#

        public string BookName { get; set; } //Newly added
        public string MemberName { get; set; } //Added
        public int ReservationId { get; set; }
        public DateTime? CheckOutDate { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? CheckInDate { get; set; }
    }
}
