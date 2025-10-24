using AutoMapper.Execution;
using Microsoft.EntityFrameworkCore;
using MiniProjectA_WebAPI.Data;
using MiniProjectA_WebAPI.Dto;
using MiniProjectA_WebAPI.Interface;
using MiniProjectA_WebAPI.Models;

namespace MiniProjectA_WebAPI.Repository
{
    public class FineRepository : IFineRepository
    {
        private readonly DataContext _context;

        public FineRepository(DataContext context)
        {
            _context = context;
        }
        public bool CreateFine(Fine fine)
        {
         
            _context.Fines.Add(fine);
            return Save();
        }

        public bool DeleteFine(Fine fine)
        {
            _context.Remove(fine);
            return Save();  
        }

        public bool FineExists(int FineId)
        {
            return _context.Fines.Any(a => a.FineId == FineId);
        }

        public Fine GetFine(int id)
        {
            return _context.Fines.Where(b => b.FineId == id).FirstOrDefault();
        }
        public FineDto GetFineRead(int fineId)
        {
          

            return _context.Fines.Where(c => c.FineId == fineId).Select(d => new FineDto
            {
                FineId = d.FineId,
                LoanId = d.LoanId,
                MemberId = d.MemberId,
                Amount = d.Amount,
                Status = d.Status,
                MemberName = d.Loan.Member.Name,
                BookName = d.Loan.Reservation.BookName
            }).FirstOrDefault();
        }

        public ICollection<Fine> GetFinesByLoan(int LoanId)
        {
            return _context.Fines.Where(c => c.Loan.LoanId  == LoanId).ToList();
        }
        public FineDto GetFinesByLoanRead(int LoanId)
        {
            return _context.Fines.Where(c => c.Loan.LoanId == LoanId).Select(d => new FineDto
            {
                FineId = d.FineId,
                LoanId = d.LoanId,
                MemberId = d.MemberId,
                Amount = d.Amount,
                Status = d.Status,
                MemberName = d.Loan.Member.Name,
                BookName = d.Loan.Reservation.BookName
            }).FirstOrDefault();
        }

        public ICollection<Fine> GetFines()
        {
           return _context.Fines.ToList();
        }
        public ICollection<FineDto> GetFinesRead()

        {
            

            return _context.Fines.Include(d => d.Loan).Select(d => new FineDto
            {
                FineId = d.FineId,
                LoanId = d.LoanId,
                MemberId = d.MemberId,
                Amount = d.Amount,
                Status = d.Status,
                MemberName = d.Loan.Member.Name,
               // MemberName = d.Member.Name,
               BookName = d.Loan.Reservation.BookName
            }).ToList();

        }

        public ICollection<FineDto> GetFinesByMemberRead(int MemberId)
        {
            return _context.Fines.Where(d => d.Member.MemberId == MemberId).Include(a => a.Loan).Select(d => new FineDto
              {
                FineId = d.FineId,
                LoanId = d.LoanId,
                MemberId = d.MemberId,
                Amount = d.Amount,
                Status = d.Status,
                MemberName = d.Loan.Member.Name,
                BookName = d.Loan.Reservation.BookName
            }).ToList();
            //    return _context.Loans.Where(d => d.Member.MemberId == MemberId).ToList();

        }


        public ICollection<Fine> GetUnpaidFines()
        {
            return _context.Fines.Where(d => d.Status.Equals("Unpaid")).ToList();
        }

        public bool Save()
        {
            var s = _context.SaveChanges();
            return s > 0 ? true: false;
        }

        public bool UpdateFine(Fine fine)
        {
            
           _context.Update(fine);
            return Save();
        }

      
    }
}
