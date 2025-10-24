namespace MiniProjectA_Website.Models

{
    public class MemberDto
    {
        public int MemberId { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }

        /*The membershipId is createdd although it won't be displayed*/
       //public string MemberShipId { get; }/*Should not be able to set on api*/

        //    public ICollection<Loan> Loan { get; set; } //Loan made by the member
        //   public ICollection<Reservation> Reservations { get; set; } //Reservations made by the member
    }
}
