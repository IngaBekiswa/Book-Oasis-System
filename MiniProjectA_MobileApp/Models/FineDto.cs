using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniProjectA_MobileApp.Models
{
    public class FineDto
    {
        public int FineId { get; set; }
        public int LoanId { get; set; } //Is it really needed....
                                        //    public Loan? Loan { get; set; } //1 Loan for the 1 fine
        public decimal? Amount { get; set; }

        public string Status { get; set; }  //Paid or Unpaid
        public string BookName { get; set; } //Newly added
        public string MemberName { get; set; } //added
    }
}
