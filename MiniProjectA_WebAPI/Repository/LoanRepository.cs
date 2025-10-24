using AutoMapper.Execution;
using Microsoft.EntityFrameworkCore;
using MiniProjectA_WebAPI.Data;
using MiniProjectA_WebAPI.Dto;
using MiniProjectA_WebAPI.Interface;
using MiniProjectA_WebAPI.Models;
using System.Linq;

namespace MiniProjectA_WebAPI.Repository
{
    public class LoanRepository: ILoanRepository
    {
        private readonly DataContext _context;
        private readonly IFineRepository _fineRepository;
        public LoanRepository(DataContext context,IFineRepository fineRepository )
        {
            _context = context;
            _fineRepository = fineRepository;
        }

        public bool CreateLoan(Loan loan)
        {
           
                _context.Loans.Add(loan);
                return Save();
       
        }

        public bool DeleteLoan(Loan loan)
        {
            _context.Remove(loan);
            return Save();
        }

        public ICollection<Loan> GetActiveLoans()
        {
            //Loan is still active if it has not been checked in...
           return _context.Loans.Where(c => c.CheckInDate.Equals(null)).ToList();
        }

        public ICollection<LoanDto> GetActiveLoansRead()
        {
            //Loan is still active if it has not been checked in...
          
            return _context.Loans.Where(c => c.CheckInDate.Equals(null)).Include(a => a.Reservation).ThenInclude(b => b.BookCopy).ThenInclude(c => c.Book).Include(
           a => a.Reservation).ThenInclude(b => b.Member).Select(a => new LoanDto
           {
               LoanId = a.LoanId,
               BookName = a.Reservation.BookName,
               MemberName = a.Member.Name,
             //  ReservationId = a.Reservation.ReservationId,
               CheckOutDate = a.CheckOutDate,
               DueDate = a.DueDate,
               CheckInDate = a.CheckInDate
           }).ToList();
        }

        public ICollection<LoanDto> GetLateLoansRead()
        {
           
            var lateLoans =  _context.Loans.Where(a => (a.DueDate < DateTime.Now & a.CheckInDate == null) || a.DueDate < a.CheckInDate).Include(a => a.Member).Select(a => new LoanDto
            {
                LoanId = a.LoanId,
                BookName = a.Reservation.BookName,
                MemberName = a.Member.Name,
                MemberId = a.MemberId,
                ReservationId = a.ReservationId,
                CheckOutDate = a.CheckOutDate,
                DueDate = a.DueDate,
                CheckInDate = a.CheckInDate
            }).ToList();


            foreach (var lateLoan in lateLoans)
            {
                var fine = _context.Fines.FirstOrDefault(b => b.LoanId == lateLoan.LoanId);
                //var fineExists = _fineRepository.FineExists(lateLoan.LoanId);
                var fineExists = _context.Fines.Any(c => c.LoanId == lateLoan.LoanId);
                var daysLate = (DateTime.Now - lateLoan.DueDate).Value;
                var fineAmount = daysLate.Days * 25; //R25 Per Day Fee 
                if (!fineExists)
                {
                    //var daysLate = (DateTime.Now - lateLoan.DueDate).Value;
                    //var fineAmount = daysLate.Days * 25; //R25 Per Day Fee 

                    _context.Fines.Add(new Fine
                    {
                        LoanId = lateLoan.LoanId,
                        MemberId = lateLoan.MemberId,
                        Amount = fineAmount,
                        Status = "Unpaid"
                                            
                                           
                                          
                    });

                }
                else if(fine.Status == "Unpaid")
                {
                    //Updating the fine
                    fine.Amount = fineAmount;
                    _context.Update(fine);
                }
            }
            //  Save();
            _context.SaveChanges();

            return lateLoans;
            //Works
            //return _context.Loans.Where(a => (a.DueDate < DateTime.Now & a.CheckInDate == null) || a.DueDate < a.CheckInDate).Include(a => a.Reservation).ThenInclude(b => b.BookCopy).ThenInclude(c => c.Book).Include(
            //  a => a.Reservation).ThenInclude(b => b.Member).Select(a => new LoanDto
            //  {
            //      LoanId = a.LoanId,
            //      BookName = a.Reservation.BookName,
            //      MemberName = a.Member.Name,
            //      ReservationId = a.Reservation.ReservationId,
            //      CheckOutDate = a.CheckOutDate,
            //      DueDate = a.DueDate,
            //      CheckInDate = a.CheckInDate
            //  }).ToList();
        }

        public ICollection<Loan> GetLateLoans()
        {
            //Check if current date and time have exceeded the due date...
            return _context.Loans.Where(a => a.DueDate < DateTime.Now).ToList();
        }

        public LoanDto GetLoanRead(int id)
        {
            return _context.Loans.Where(d => d.LoanId == id).Include(e => e.Reservation).ThenInclude(f => f.Member).Include(a => a.Reservation).ThenInclude(b => b.BookCopy)
                .ThenInclude(c => c.Book).Select(a => new LoanDto
                {
                    LoanId = a.LoanId,
                    BookName = a.Reservation.BookName,
                    MemberName = a.Member.Name,
                    ReservationId = a.Reservation.ReservationId,
                    MemberId = a.Reservation.MemberId,
                    CheckOutDate = a.CheckOutDate,
                    DueDate = a.DueDate,
                    CheckInDate = a.CheckInDate

                }).FirstOrDefault();
           // return _context.Loans.Where(b => b.LoanId == id).FirstOrDefault();
        }

        public Loan GetLoan(int id)
        {
             return _context.Loans.Where(b => b.LoanId == id).FirstOrDefault();
        }

        public ICollection<LoanDto> GetLoans()
        {
            ////return _context.Loans.ToList();
            //return _context.Loans.Include(a => a.Reservation).ThenInclude(b=> b.BookCopy).ThenInclude(c=>c.Book).Include(
            //    a=>a.Reservation).ThenInclude(b=> b.Member).Select(a => new LoanDto
            //return _context.Loans.ToList();
            return _context.Loans.Include(a => a.Member).Select(a => new LoanDto
                {
                 LoanId = a.LoanId,
                 BookName = a.Reservation.BookName,
                 MemberName  = a.Member.Name,
                 MemberId = a.MemberId,
                 ReservationId = a.ReservationId,
                 CheckOutDate = a.CheckOutDate,
                DueDate = a.DueDate,
                 CheckInDate = a.CheckInDate
                }).ToList();
            
        }

        public ICollection<LoanDto> GetLoansByMemberRead(int MemberId)
        {
            return _context.Loans.Where(d => d.Member.MemberId == MemberId).Include(a => a.Reservation).ThenInclude(b => b.BookCopy).ThenInclude(c => c.Book).Include(
              a => a.Reservation).ThenInclude(b => b.Member).Select(a => new LoanDto
              {
                  LoanId = a.LoanId,
                  BookName = a.Reservation.BookName,
                  MemberName = a.Member.Name,
              //    MemberId = a.MemberId,
            //      ReservationId = a.ReservationId,
                  CheckOutDate = a.CheckOutDate,
                  DueDate = a.DueDate,
                  CheckInDate = a.CheckInDate
              }).ToList();
            //    return _context.Loans.Where(d => d.Member.MemberId == MemberId).ToList();

        }

        public bool LoanExists(int LoanId)
        {
            return _context.Loans.Any(e => e.LoanId == LoanId);
        }

        public bool Save()
        {
            var s = _context.SaveChanges();
            return s > 0 ? true : false;
        }

        public bool UpdateLoan(Loan loan)
        {
            //  var reservation = _context.Reservations.Include(a => a.BookCopy).ThenInclude(b => b.Book).Include(c => c.Member).FirstOrDefault(d =>
            //     d.ReservationId == loan.ReservationId);
            //  if (reservation == null)
            //      return false;
            ////  loan.Reservation.BookName = reservation.BookName;
            //  loan.MemberId = reservation.MemberId;
            //  loan.ReservationId = reservation.ReservationId; //Added
            //var reservation = _context.Reservations.Include(a => a.BookCopy).ThenInclude(b => b.Book).Include(c => c.Member).FirstOrDefault(d =>
            //   d.ReservationId == loan.ReservationId);
            //var ress = _context.Loans.Include(a => a.Member).FirstOrDefault();
            // var r = _context.Reservations.Where(b => b.ReservationId == loan.ReservationId).FirstOrDefault();
            // if (r == null)
            //     return false;
            //loan.MemberId = ress.MemberId;
            //loan.ReservationId = ress.ReservationId;//added
            _context.Update(loan);
            return Save();
        }
    }
}
