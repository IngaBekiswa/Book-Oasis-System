using MiniProjectA_WebAPI.Dto;
using MiniProjectA_WebAPI.Models;

namespace MiniProjectA_WebAPI.Interface
{
    public interface ILoanRepository
    {
        ICollection<LoanDto> GetLoans();
        //Get Methods
        //      ICollection<Loan> GetLoans();
     //   ICollection<Loan> GetActiveLoans();
        ICollection<LoanDto> GetActiveLoansRead();
        //ICollection<Loan> GetLoansByMember(int MemberId);
        ICollection<LoanDto> GetLoansByMemberRead(int MemberId);
        ICollection<Loan> GetLateLoans();
        ICollection<LoanDto> GetLateLoansRead();
        Loan GetLoan(int id);
        LoanDto GetLoanRead(int Id);

        bool LoanExists(int LoanId);

        //Create Methods

        bool CreateLoan(Loan loan);
        bool Save();

        //Update Method
        bool UpdateLoan(Loan loan);

        //Delete Method
        bool DeleteLoan(Loan loan);
    }
}
