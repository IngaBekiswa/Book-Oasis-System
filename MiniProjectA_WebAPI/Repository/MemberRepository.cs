using MiniProjectA_WebAPI.Data;
using MiniProjectA_WebAPI.Interface;
using MiniProjectA_WebAPI.Models;

namespace MiniProjectA_WebAPI.Repository
{
    public class MemberRepository:IMemberRepository 
    {
        private readonly DataContext _context;
        public MemberRepository(DataContext context)
        {
            _context = context;
        }

        public bool CreateMember(Member member)
        {
            var ngoku = DateTime.Now;
            string year = ngoku.Year.ToString();
            string month = ngoku.Month.ToString("D2");

            int c = _context.Members.Count(a => a.MemberShipId.StartsWith(year + month));
            int s = c + 1;
            member.MemberShipId = $"{year}{month}{s:D6}";

            _context.Add(member);
            return Save();
        }

        public bool DeleteMember(Member member)
        {
            _context.Remove(member);
            return Save();
        }

        public Member GetMember(int id)
        {
            return _context.Members.Where(a => a.MemberId == id).FirstOrDefault();
        }

        public Member GetMembersByEmail(string email)
        {
            return _context.Members.Where(b => b.Email == email).FirstOrDefault();
        }

        public ICollection<Loan> GetMemberLoans(int MemberId)
        {
            return _context.Loans.Where(c => c.Member.MemberId == MemberId).ToList();
        }

        public ICollection<Reservation> GetMemberReservations(int MemberId)
        {
            return _context.Reservations.Where(d => d.Member.MemberId==MemberId).ToList();
        }

        public ICollection<Member> GetMembers()
        {
            return _context.Members.ToList();
        }

        public bool MemberExists(int MemberId)
        {
            return _context.Members.Any(e => e.MemberId == MemberId);
        }

        public bool Save()
        {
            var s = _context.SaveChanges();
            return s> 0 ? true : false;
        }

        public bool UpdateMember(Member member)
        {
            _context.Update(member);
            return Save();
        }

        public bool MemberExistsByEmail(string email)
        {
            return _context.Librarians.Any(l => l.Email.ToLower() == email.ToLower());
        }
    }
}
