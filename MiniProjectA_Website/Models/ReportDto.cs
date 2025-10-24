using System;

namespace MiniProjectA_Website.Models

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
