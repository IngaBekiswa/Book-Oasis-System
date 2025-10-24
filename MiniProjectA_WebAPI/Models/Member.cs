namespace MiniProjectA_WebAPI.Models
{
    public class Member
    {
        public int MemberId { get; set; }
        public string? Name { get; set; }
        public string? Address { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
        public string? MemberShipId { get; set; }
        public ICollection<Loan>? Loan { get; set; } //Loan made by the member
        public ICollection<Reservation>? Reservations { get; set; } //Reservations made by the member
        public ICollection<Fine>? Fines { get; set; } //Fine made by the member
    }
}
