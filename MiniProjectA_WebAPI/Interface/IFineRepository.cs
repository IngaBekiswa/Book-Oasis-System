using MiniProjectA_WebAPI.Dto;
using MiniProjectA_WebAPI.Models;

namespace MiniProjectA_WebAPI.Interface
{
    public interface IFineRepository
    {
        //Get Methods
        //    ICollection<Fine> GetFines();
        ICollection<FineDto> GetFinesRead();
        Fine GetFine(int id);
        FineDto GetFineRead(int fineId);

        ICollection<Fine> GetUnpaidFines();
        ICollection<Fine> GetFinesByLoan(int LoanId);
        FineDto GetFinesByLoanRead(int LoanId);

        ICollection<FineDto> GetFinesByMemberRead(int MemberId);
        bool FineExists(int FineId);

        //Create Methods

        bool CreateFine(Fine fine);
        bool Save();

        //Update Method
        bool UpdateFine(Fine fine);
        //bool UpdateFine(FineDto fine);
        //Delete Method
        bool DeleteFine(Fine fine);
    }
}
