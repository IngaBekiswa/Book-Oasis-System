using MiniProjectA_WebAPI.Models;

namespace MiniProjectA_WebAPI.Interface
{
    public interface IBookCopyRepository
    {
        //Get Methods
        ICollection<BookCopy> GetBookCopies();
        BookCopy GetBookCopy(int id);
    

        ICollection<BookCopy> GetBookCopiesByBookId(int BookId);
        ICollection<BookCopy> GetAvailableBookCopiesForBookById(int BookId);
        bool BookCopyExists(int BookCopyId);
        bool BookCopyNumberExists(BookCopy BC);
        //Create Methods

        bool CreateBookCopy(BookCopy bookcopy);
        bool Save();

        //Update Method
        bool UpdateBookCopy(BookCopy bookcopy);

        //Delete Method
        bool DeleteBookCopy(BookCopy bookcopy);
    }
}
