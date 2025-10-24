using MiniProjectA_WebAPI.Dto;
using MiniProjectA_WebAPI.Models;

namespace MiniProjectA_WebAPI.Interface
{
    public interface IBookRepository
    {
        //Get Methods
        ICollection<Book> GetBooks();
        Book GetBook(int id);
        Book GetBookByISBN(string isbn);

        ICollection<Book> GetBooksByAutor(string Author);
        ICollection<Book> GetBooksByGenre(string genre);
        ICollection<Book> GetBooksByTitle(string title);
        ICollection<InventoryDto> GetInventory();
        bool BookExists(int BookId);
        bool BookExistsByISBN(string isbn);
        //Create Methods

        bool CreateBook(Book book);
        bool Save();

        //Update Method
        bool UpdateBook(Book book);

        //Delete Method
        bool DeleteBook(Book book);
    }
}
