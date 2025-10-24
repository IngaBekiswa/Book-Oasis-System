using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniProjectA_MobileApp.Models

{
    public class ReservationDto
    {
        public int ReservationId { get; set; }
        public int BookCopyId { get; set; }
        public string BookName { get; set; }
        public int MemberId { get; set; }
 //       public Member Member { get; set; }
        public DateTime? ReservationDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string Status { get; set; } //"Active", "Collected", "Cancelled", "Expired"
        public string MemberName { get; set; }
    }
}
