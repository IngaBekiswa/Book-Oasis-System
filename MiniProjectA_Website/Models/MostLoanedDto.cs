using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MiniProjectA_Website.Models
{
    public class MostLoanedDto
    {
        public string BookName { get; set; }
        public int NumberOfTimesLoaned { get; set; }
    }
}