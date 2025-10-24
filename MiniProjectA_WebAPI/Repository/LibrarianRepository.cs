using MiniProjectA_WebAPI.Data;
using MiniProjectA_WebAPI.Interface;
using MiniProjectA_WebAPI.Models;

namespace MiniProjectA_WebAPI.Repository
{
    public class LibrarianRepository: ILibrarianRepository
    {
        private readonly DataContext _context;
        public LibrarianRepository(DataContext context)
        {
            _context = context;
        }

        public bool CreateLibrarian(Librarian librarian)
        {
            _context.Add(librarian);
            return Save();
        }

        public bool DeleteLibrarian(Librarian librarian)
        {
           _context.Remove(librarian);
            return Save();
        }

        public Librarian GetLibrarian(int id)
        {
            return _context.Librarians.Where(a => a.LibrarianId == id).FirstOrDefault();
        }

        public ICollection<Librarian> GetLibrarians()
        {
            return _context.Librarians.ToList();
        }

        public Librarian GetLibrarianssByEmail(string email)
        {
            return _context.Librarians.Where(b => b.Email == email).FirstOrDefault();
        }

        public ICollection<Report> GetReportsByLibrarian(int LibrarianId)
        {
            return _context.Reports.Where(c => c.Librarian.LibrarianId == LibrarianId).ToList();
        }

        public bool LibrarianExists(int LibrarianId)
        {
            return _context.Librarians.Any(b => b.LibrarianId == LibrarianId);
        }

        public bool Save()
        {
            var s = _context.SaveChanges();
            return s > 0 ? true : false;
        }

        public bool UpdateLibrarian(Librarian librarian)
        {
            _context.Update(librarian);
            return Save();
        }

        public bool LibrarianExistsByEmail(string email)
        {
            return _context.Librarians.Any(l => l.Email.ToLower() == email.ToLower());
        }
    }
}
