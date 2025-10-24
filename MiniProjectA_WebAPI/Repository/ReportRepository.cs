using Microsoft.EntityFrameworkCore;
using MiniProjectA_WebAPI.Data;
using MiniProjectA_WebAPI.Dto;
using MiniProjectA_WebAPI.Interface;
using MiniProjectA_WebAPI.Models;

namespace MiniProjectA_WebAPI.Repository
{
    public class ReportRepository:IReportRepository
    {
        private readonly DataContext _context;
        public ReportRepository(DataContext context)
        {
            _context = context;
        }

        public bool CreateReport(Report report)
        {
            _context.Add(report);
            return Save();
        }

        public bool DeleteReport(Report report)
        {
             _context.Remove(report);
            return Save();
        }

        public Report GetReport(int id)
        {
            return _context.Reports.Where(a => a.ReportId == id).FirstOrDefault();
        }

        public ICollection<Report> GetReports()
        {
            return _context.Reports.ToList();
        }

        public ICollection<Report> GetReportsByLibrarians(int id)
        {
            return _context.Reports.Where(b => b.Librarian.Role.Equals("Librarian")).ToList();
        }

        public ICollection<MostLoanedBooksDto> GetMostLoanedBooks()
        {
            return _context.Loans.Include(a => a.BookCopy).ThenInclude(b => b.Book).GroupBy(b => b.Reservation.BookName).Select(c => new MostLoanedBooksDto
            {
                BookName = c.Key,
                NumberOfTimesLoaned = c.Count()
            }).OrderByDescending(d => d.NumberOfTimesLoaned).ToList();
        }

        public ICollection<MostPopularGenresDto> GetMostPopularGenres()
        {
            return _context.Loans.Include(e => e.BookCopy).ThenInclude(f => f.Book).GroupBy(g => g.Reservation.BookCopy.Book.Genre).Select(h => new MostPopularGenresDto
            {
                Genre = h.Key,
                LoantCounter = h.Count()
            }).OrderByDescending(d => d.LoantCounter).ToList();
        }

        public ICollection<Report> GetReportsByManagers(int ManagerId)
        {
            return _context.Reports.Where(b => b.Librarian.Role.Equals("Manager")).ToList();
        }

        public bool ReportExists(int ReportId)
        {
            return _context.Reports.Any(c => c.ReportId == ReportId);
        }

        public bool Save()
        {
            var s = _context.SaveChanges();
            return s > 0 ? true : false;
        }

        public bool UpdateReport(Report report)
        {
           _context.Update(report);
            return Save();
        }
    }
}
