using MiniProjectA_WebAPI.Models;

namespace MiniProjectA_WebAPI.Interface
{
    public interface ILibrarianRepository
    {
        //Get Methods
        ICollection<Librarian> GetLibrarians();
        ICollection<Report> GetReportsByLibrarian(int LibrarianId);
        Librarian GetLibrarian(int id);
        Librarian GetLibrarianssByEmail(string email);

        bool LibrarianExists(int LibrarianId);
        bool LibrarianExistsByEmail(string email);
        //Create Methods

        bool CreateLibrarian(Librarian librarian);
        bool Save();

        //Update Method
        bool UpdateLibrarian(Librarian librariane);

        //Delete Method
        bool DeleteLibrarian(Librarian librarian);
    }
}
