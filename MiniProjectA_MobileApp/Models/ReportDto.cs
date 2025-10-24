using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniProjectA_MobileApp.Models

{
    public class ReportDto
    {
        public int ReportId { get; set; }
    //    public Librarian Librarian { get; set; }
        public DateTime? GeneratedDate { get; set; }
        public string ReportType { get; set; } //"Inventory", "MemberActivity", "UsageStatistics"
        public string Data { get; set; }
    }
}
