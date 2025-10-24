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
    public class LibrarianController : Controller
    {
        private readonly ILibrarianRepository _librarianRepository;
        private readonly IReportRepository _reportRepository;
        private readonly IMapper _mapper;

        public LibrarianController(ILibrarianRepository librarianRepository, IMapper mapper, IReportRepository reportRepository)
        {
            _librarianRepository = librarianRepository;
            _mapper = mapper;
            _reportRepository = reportRepository;
        }

        [HttpGet]
        [ProducesResponseType(200, Type = typeof(IEnumerable<Librarian>))]

        public IActionResult GetLibrarians()
        {
            var librarians = _mapper.Map<List<LibrarianDto>>(_librarianRepository.GetLibrarians());

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            return Ok(librarians);
        }

        [HttpGet("{librarianId}")]
        [ProducesResponseType(200, Type = typeof(Librarian))]
        [ProducesResponseType(400)]
        public IActionResult GetLibrarian(int librarianId)
        {
            if (!_librarianRepository.LibrarianExists(librarianId))
                return NotFound();

            var librarian = _mapper.Map<LibrarianDto>(_librarianRepository.GetLibrarian(librarianId));

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(librarian);
        }

        [HttpGet("librarian/{librarianId}")]
        [ProducesResponseType(200, Type = typeof(Librarian))]
        [ProducesResponseType(400)]
        public IActionResult GetReportsByLibrarian(int librarianId)
        {
            var reports = _mapper.Map<List<ReportDto>>(_reportRepository.GetReportsByLibrarians(librarianId));
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(reports);
        }

        [HttpPost]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        public IActionResult CreateLibrarian([FromBody] LibrarianDto librarianCreate)
        {

            if (librarianCreate == null)
                return BadRequest(ModelState);

            if (_librarianRepository.LibrarianExists(librarianCreate.LibrarianId))
            {
                ModelState.AddModelError("", "Librarian already exists");
                return StatusCode(422, ModelState);
            }

            if (_librarianRepository.LibrarianExistsByEmail(librarianCreate.Email))
            {
                ModelState.AddModelError("", "A librarian with this email already exists");
                return StatusCode(422, ModelState);
            }

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var librarianMap = _mapper.Map<Librarian>(librarianCreate);

            if (!_librarianRepository.CreateLibrarian(librarianMap))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }

            return Ok("Successfully Created");
        }


        [HttpPut("{librarianId}")]
        [ProducesResponseType(400)]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]

        public IActionResult UpdateBook(int librarianId, [FromBody] LibrarianDto updatedLibrarian)
        {
            if (updatedLibrarian == null)
                return BadRequest(ModelState);

            if (librarianId != updatedLibrarian.LibrarianId)
                return BadRequest(ModelState);

            if (!_librarianRepository.LibrarianExists(librarianId))
                return NotFound();
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var librarianMap = _mapper.Map<Librarian>(updatedLibrarian);

            if (!_librarianRepository.UpdateLibrarian(librarianMap))
            {
                ModelState.AddModelError("", "Something went wrong while updating");
                return StatusCode(500, ModelState);
            }
            return NoContent();
        }

        [HttpDelete("{librarianId}")]
        [ProducesResponseType(400)]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]

        public IActionResult DeleteLibrarian(int librarianId)
        {
            if (!_librarianRepository.LibrarianExists(librarianId))
            {
                return NotFound();
            }

            var librarianToDelete = _librarianRepository.GetLibrarian(librarianId);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!_librarianRepository.DeleteLibrarian(librarianToDelete))
            {
                ModelState.AddModelError("", "Something went wrong deleting librarian");
            }

            return Ok("Deleted Successfullly");
        }

        [HttpPost("login")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]

        public IActionResult LoginLibrarian([FromBody] LibrarianDto librarianCreate)
        {

            var librarians = _librarianRepository.GetLibrarians();

            if (librarians == null)
                return NotFound();

            foreach (var librarian in librarians)
            {
                if (librarian.Email == librarianCreate.Email && librarian.Password == librarianCreate.Password)
                {
                    return Ok("Successfully logged in:" + librarian.Email);
                }
            }
            ModelState.AddModelError("", "Invalid Email or Password");
            return StatusCode(500, ModelState);
        }

        [HttpGet("email")]
        [ProducesResponseType(200, Type = typeof(Librarian))]
        [ProducesResponseType(400)]

        public IActionResult GetLibrarianByEmail(string librarianEmail)
        {
            //if (!_memberRepository.MemberExistsByEmail(memberEmail))
            //     return NotFound();

            var librarian = _mapper.Map<LibrarianDto>(_librarianRepository.GetLibrarianssByEmail(librarianEmail));

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(librarian);
        }

    }
}
