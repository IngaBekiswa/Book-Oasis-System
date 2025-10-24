using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using MiniProjectA_WebAPI.Data;
using MiniProjectA_WebAPI.Dto;
using MiniProjectA_WebAPI.Interface;
using MiniProjectA_WebAPI.Models;

namespace MiniProjectA_WebAPI.Repository
{
    public class BookRepository:IBookRepository
    {
        //Way to get our database calls
        private readonly DataContext _context;
        public BookRepository(DataContext context)
        {
            _context = context;
        }

        public bool BookExists(int BookId)
        {
            return _context.Books.Any(a => a.BookId == BookId);
        }

        public bool CreateBook(Book book)
        {
             _context.Add(book);
            _context.SaveChanges();
            //Create 20 copies for each book


            var c = new List<BookCopy>();
            for (int a = 1; a < 21; a++)
            {
                c.Add(new BookCopy
                {
                    BookId = book.BookId,
                    copyNumber = a,
                    AvailabityStatus = true,
                    Condition = "New"
                });
            }
            _context.BookCopies.AddRange(c);
            _context.SaveChanges();

            book.BookCopies = c;



            return true;
        }

        public bool DeleteBook(Book book)
        {
            var books = _context.Books.Include(a => a.BookCopies).FirstOrDefault(b => b.BookId == book.BookId);

            bool isLoaned = _context.BookCopies.Any(c => c.Book.BookId == book.BookId && c.AvailabityStatus == false );  // any copy that has been loaned....
            if(isLoaned)
            {
                bool toReturn = false;
                return toReturn; //Can't delete
            }
            else 
            {
                if (books != null)
                {
                    _context.Books.Remove(books);
                }
            }

            //if (books != null)
            //{
            //    _context.Books.Remove(books);
            //    //  _context.Remove(book);
            //}
        
            
            return Save();
        }

        public Book GetBook(int id)
        {
            return _context.Books.Where(b => b.BookId == id).FirstOrDefault();
        }

        public Book GetBookByISBN(string isbn)
        {
            return _context.Books.Where(c => c.ISBN == isbn).FirstOrDefault();
        }

        public ICollection<Book> GetBooks()
        {
            return _context.Books.ToList();
        }

        public ICollection<InventoryDto> GetInventory()
        {
            return _context.Books.Select(d => new InventoryDto
            { 
              BookName = d.Title,
              TotalCopies = 20,
              CheckedOutCopies = d.BookCopies.Count(e => e.AvailabityStatus == false), 
              AvailableCopies = d.BookCopies.Count(f => f.AvailabityStatus)
            }).ToList();

        }

        public ICollection<Book> GetBooksByAutor(string Author)
        {
            return _context.Books.Where(d => d.Author == Author).ToList();
        }

        public ICollection<Book> GetBooksByGenre(string genre)
        {
            return _context.Books.Where(d => d.Genre == genre).ToList();
        }

        public ICollection<Book> GetBooksByTitle(string title)
        {
         return _context.Books.Where(d => d.Title.ToLower() == title.ToLower()).ToList();
         //  return _context.Books.Where(d => d.Title.ToLower == title.ToLower).Select(equal)
        }

        public bool Save()
        {
            var s = _context.SaveChanges();
            return s > 0 ? true : false;
        }

        public bool UpdateBook(Book book)
        {
            _context.Update(book);
            return Save();
        }

        public bool BookExistsByISBN(string isbn)
        {
            return _context.Books.Any(e => e.ISBN.ToLower() == isbn.ToLower());

        }

        //Added...
        //public ICollection<BookAvailabilityDto> GetAvailabilityDtos()
        //{
        //    return 
        //}
    }
}
