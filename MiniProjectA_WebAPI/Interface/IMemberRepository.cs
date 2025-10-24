using MiniProjectA_WebAPI.Models;

namespace MiniProjectA_WebAPI.Interface
{
    public interface IMemberRepository
    {
        //Get Methods
        ICollection<Member> GetMembers();
        Member GetMembersByEmail(string email);
        ICollection<Reservation> GetMemberReservations(int MemberId);
        ICollection<Loan> GetMemberLoans(int MemberId);
        Member GetMember(int id);


        bool MemberExists(int MemberId);
        bool MemberExistsByEmail(string email);
        //Create Methods

        bool CreateMember(Member member);
        bool Save();

        //Update Method
        bool UpdateMember(Member member);

        //Delete Method
        bool DeleteMember(Member member);
    }
}
