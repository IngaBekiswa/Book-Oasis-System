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
    public class BookCopyController: Controller
    {
        private readonly IBookCopyRepository _bookcopyRepository;
        private readonly IMapper _mapper;
        public BookCopyController(IBookCopyRepository bookcopyRepository, IMapper mapper)
        {
            _bookcopyRepository = bookcopyRepository;
            _mapper = mapper;
        }

        [HttpGet]
        [ProducesResponseType(200, Type = typeof(IEnumerable<BookCopy>))]
        public IActionResult GetBookCopies()
        {
            var books = _mapper.Map<List<BookCopyDto>>(_bookcopyRepository.GetBookCopies());

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            return Ok(books);
        }

        [HttpGet("bookcopy/{bookcopyId}")]
        [ProducesResponseType(200, Type = typeof(BookCopy))]
        [ProducesResponseType(400)]

        public IActionResult GetBookCopy(int bookcopyId)
        {
            if (!_bookcopyRepository.BookCopyExists(bookcopyId))
                return NotFound();

            var book = _mapper.Map<BookCopyDto>(_bookcopyRepository.GetBookCopy(bookcopyId));

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(book);
        }
        [HttpGet("book/{bookId}")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<BookCopy>))]
        [ProducesResponseType(400)]
        public IActionResult GetBookCopiesByBookId(int bookId)
        {

            var books = _mapper.Map<List<BookCopyDto>>(_bookcopyRepository.GetBookCopiesByBookId(bookId));

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            return Ok(books);
        }

        [HttpGet("{bookId}")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<BookCopy>))]
        [ProducesResponseType(400)]
        public IActionResult GetAvailableBookCopiesForBookById(int bookId)
        {

            var books = _mapper.Map<List<BookCopyDto>>(_bookcopyRepository.GetAvailableBookCopiesForBookById(bookId));

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            return Ok(books);
        }


        [HttpPost]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]

        public IActionResult CreateBookCopy([FromBody] BookCopyDto bookcopyCreate)
        {

            if (bookcopyCreate == null)
                return BadRequest(ModelState);

            // Check if book already exists
            if (_bookcopyRepository.BookCopyExists(bookcopyCreate.BookCopyId))
            {
                ModelState.AddModelError("", "BookCopy already exists");
                return StatusCode(422, ModelState);
            }

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var bookcopyMap = _mapper.Map<BookCopy>(bookcopyCreate);

            if (!_bookcopyRepository.CreateBookCopy(bookcopyMap))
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

        public IActionResult UpdateBookCopy(int bookcopyId, [FromBody] BookCopyDto updatedBookCopy)
        {
            if (updatedBookCopy == null)
                return BadRequest(ModelState);

            if (bookcopyId != updatedBookCopy.BookId)
                return BadRequest(ModelState);

            if (!_bookcopyRepository.BookCopyExists(bookcopyId))
                return NotFound();
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var bookcopyMap = _mapper.Map<BookCopy>(updatedBookCopy);

            if (!_bookcopyRepository.UpdateBookCopy(bookcopyMap))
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

        public IActionResult DeleteBookCopy(int bookId)
        {
            if (!_bookcopyRepository.BookCopyExists(bookId))
            {
                return NotFound();
            }

            var bookcopyToDelete = _bookcopyRepository.GetBookCopy(bookId);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!_bookcopyRepository.DeleteBookCopy(bookcopyToDelete))
            {
                ModelState.AddModelError("", "Something went wrong deleting book copy");
            }

            return Ok("Deleted Successfullly");
        }
    }
}
