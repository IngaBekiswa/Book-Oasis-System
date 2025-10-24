using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using MiniProjectA_WebAPI.Dto;
using MiniProjectA_WebAPI.Interface;
using MiniProjectA_WebAPI.Models;
using MiniProjectA_WebAPI.Repository;

namespace MiniProjectA_WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : Controller
    {
        private readonly IBookRepository _bookRepository;
     //   private readonly IAuthorRepository _authorRepository;
        private readonly IMapper _mapper;
        public BookController(IBookRepository bookRepository, IMapper mapper /*IAuthorRepository authorRepository*/)
        {
            _bookRepository = bookRepository;
           // _authorRepository = authorRepository;
            _mapper = mapper;
        }

        [HttpGet]
        [ProducesResponseType(200, Type = typeof(IEnumerable<Book>))]

        public IActionResult GetBooks()
        {
            var books = _mapper.Map<List<BookDto>>(_bookRepository.GetBooks());

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            return Ok(books);
        }

        [HttpGet("{bookId}")]
        [ProducesResponseType(200, Type = typeof(Book))] //Not really necessary
        [ProducesResponseType(400)]

        public IActionResult GetBook(int bookId)
        {
            if (!_bookRepository.BookExists(bookId))
                return NotFound();

            var book = _mapper.Map<BookDto>(_bookRepository.GetBook(bookId));

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(book);
        }

        [HttpGet("book/{isbn}")]
        [ProducesResponseType(200, Type = typeof(Book))]
        [ProducesResponseType(400)]
        public IActionResult GetBookByISBN(string isbn)
        {
            var book = _mapper.Map<BookDto>(_bookRepository.GetBookByISBN(isbn));
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(book);
        }

        [HttpGet("author/{author}")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<Book>))]
        [ProducesResponseType(400)]
        public IActionResult GetBooksByAuthor(string author)
        {
            //if (!_authorRepository.AuthorExists(authorId))
            //    return NotFound();

            var books = _mapper.Map<List<BookDto>>(_bookRepository.GetBooksByAutor(author));

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            return Ok(books);
        }

        [HttpGet("genre/{genre}")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<Book>))]
        [ProducesResponseType(400)]
        public IActionResult GetBooksByGenre(string genre)
        {
            //Maybe some validation here...

            var books = _mapper.Map<List<BookDto>>(_bookRepository.GetBooksByGenre(genre));

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            return Ok(books);

        }

        [HttpGet("title/{title}")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<Book>))]
        [ProducesResponseType(400)]

        public IActionResult GetBooksByTitle(string title)
        {
            var books = _mapper.Map<List<BookDto>>(_bookRepository.GetBooksByTitle(title));

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(books);
        }

        [HttpPost]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]

        public IActionResult CreateBook([FromBody] BookDto bookCreate)
        {

            if (bookCreate == null)
                return BadRequest(ModelState);

            // Check if book already exists
            if (_bookRepository.BookExists(bookCreate.BookId))
            {
                ModelState.AddModelError("", "Book already exists");
                return StatusCode(422, ModelState);
            }
            // Check if book isbn already exists
            if (_bookRepository.BookExistsByISBN(bookCreate.ISBN))
            {
                ModelState.AddModelError("", "Book already exists");
                return StatusCode(422, ModelState);
            }

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var bookMap = _mapper.Map<Book>(bookCreate);

            if (!_bookRepository.CreateBook(bookMap))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }

            return Ok("Successfully Created");
        }

        [HttpPut("{bookId}")]
        [ProducesResponseType(400)]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]

        public IActionResult UpdateBook(int bookId, [FromBody] BookDto updatedBook)
        {
            if (updatedBook == null)
                return BadRequest(ModelState);

            if (bookId != updatedBook.BookId)
                return BadRequest(ModelState);

          
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
          
            var bookMap = _mapper.Map<Book>(updatedBook);

            if (!_bookRepository.UpdateBook(bookMap))
            {
                ModelState.AddModelError("", "Something went wrong while updating");
                return StatusCode(500, ModelState);
            }
            return NoContent();
        }

        [HttpDelete("{bookId}")]
        [ProducesResponseType(400)]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]

        public IActionResult DeleteBook(int bookId)
        {
            if (!_bookRepository.BookExists(bookId))
            {
                return NotFound();
            }

            var bookToDelete = _bookRepository.GetBook(bookId);


            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            bool deleted = _bookRepository.DeleteBook(bookToDelete);

            if(!deleted)
            {
                return Conflict("Can't delete, the Book is currently loaned out.");
            }

           // if (!_bookRepository.DeleteBook(bookToDelete))
            //{
            //    ModelState.AddModelError("", "Something went wrong deleting book");
            //}

            return Ok("Deleted Successfullly");
        }
    }
}
