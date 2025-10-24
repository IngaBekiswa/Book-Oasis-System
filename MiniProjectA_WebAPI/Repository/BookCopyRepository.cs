using MiniProjectA_WebAPI.Data;
using MiniProjectA_WebAPI.Interface;
using MiniProjectA_WebAPI.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
namespace MiniProjectA_WebAPI.Repository
{
    public class BookCopyRepository : IBookCopyRepository
    {
        private readonly DataContext _context;
        public BookCopyRepository(DataContext context)
        {
            _context = context;
        }
        public bool BookCopyExists(int BookCopyId)
        {
            return _context.BookCopies.Any(a => a.BookCopyId == BookCopyId);
        }

     public bool BookCopyNumberExists(BookCopy BC)
        {

            return _context.BookCopies.Any(b => b.copyNumber == BC.copyNumber);
        }

        
     /*   public async Task<int> GetHighestCopyNumberAsync()
        {
            return await _context.BookCopies
                .Select(c => (int?)c.copyNumber)
                .MaxAsync() ?? 0;
        }*/

  

          public bool CreateBookCopy(BookCopy bookcopy)
          {
              _context.Add(bookcopy);
              return Save();
          }

        public bool DeleteBookCopy(BookCopy bookcopy)
        {
            _context.Remove(bookcopy);
            return Save();
        }

        public ICollection<BookCopy> GetAvailableBookCopiesForBookById(int BookId)
        {
         return _context.BookCopies.Where(b => b.AvailabityStatus == true && b.BookId == BookId).ToList();
        }

        public ICollection<BookCopy> GetBookCopies()
        {
           return _context.BookCopies.ToList();
        }

        public ICollection<BookCopy> GetBookCopiesByBookId(int BookId)
        {
            return _context.BookCopies.Where(c => c.BookId == BookId).ToList();
        }

        public BookCopy GetBookCopy(int id)
        {
            return _context.BookCopies.Where(d => d.BookCopyId == id).FirstOrDefault();
        }

        public bool Save()
        {
            var s = _context.SaveChanges();
            return s > 0 ? true : false;    
        }

        public bool UpdateBookCopy(BookCopy bookcopy)
        {
           _context.Update(bookcopy);
            return Save();
        }
    }
}
