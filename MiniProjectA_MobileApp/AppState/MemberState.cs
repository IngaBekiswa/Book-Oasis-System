using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniProjectA_MobileApp.AppState
{
    public static class MemberState
    {
        public static int MemberId { get; set; }
        public static string? Name { get; set; }
        public static string? Address { get; set; }
        public static string?  PhoneNumber { get; set; }
        public static string? Email { get; set; }
        public static string? Password { get; set; }
        public static string? MemberShipId { get; set; }

        public static void logout()
        {
            MemberId = 0;
            Name = null;
            Address = null;
            PhoneNumber = null;
            Email = null;
            Password = null;
            MemberShipId = null;
        }
    }
}
