namespace MiniProjectA_WebAPI.Models
{
    public class Fine
    {
        public int FineId { get; set; }
        public int BookId { get; set; }
        public BookCopy? BookCopy { get; set; }
        public int MemberId { get; set; }  
        public Member? Member { get; set; }
        //public int LibrarianId { get; set; }
        //public Librarian? Librarian { get; set; }
  
        public int LoanId { get; set; } //Is it really needed....
        public Loan? Loan { get; set; } //1 Loan for the 1 fine
        public decimal? Amount { get; set; }
        /*public int Amount { get; set; }*/ //Cause decimals can be problematic...
        public string? Status { get; set; }  //Paid or Unpaid
    }
}
