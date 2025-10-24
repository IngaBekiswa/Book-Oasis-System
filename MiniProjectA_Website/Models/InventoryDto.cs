using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MiniProjectA_Website.Models
{
    public class InventoryDto
    {
        public string BookName { get; set; }
        public int TotalCopies { get; set; }
        public int AvailableCopies { get; set; }
        public int CheckedOutCopies { get; set; }
    }
}