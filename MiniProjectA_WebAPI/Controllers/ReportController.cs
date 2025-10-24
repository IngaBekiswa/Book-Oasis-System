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
    public class ReportController : Controller
    {
        private readonly IReportRepository _reportRepository;
        private readonly ILibrarianRepository _librarianRepository;
        private readonly IBookRepository _book;
        private readonly IMapper _mapper;

        public ReportController(IReportRepository reportRepository, IMapper mapper, ILibrarianRepository librarianRepository, IBookRepository bookRepository)
        {
            _reportRepository = reportRepository;
            _mapper = mapper;
            _librarianRepository = librarianRepository;
            _book = bookRepository;
        }

        [HttpGet]
        [ProducesResponseType(200, Type = typeof(IEnumerable<Report>))]
        public IActionResult GetReports()
        {
            var reports = _mapper.Map<List<ReportDto>>(_reportRepository.GetReports());

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            return Ok(reports);
        }

        [HttpGet("Inventory")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<InventoryDto>))]
        public IActionResult GetInventory()
        {
            var inventory = _book.GetInventory();
            return Ok(inventory);
        }

        [HttpGet("MostLoaned")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<MostLoanedBooksDto>))]
        public IActionResult GetMostLoaned()
        {
            var result = _reportRepository.GetMostLoanedBooks();
            return Ok(result);
        }


        [HttpGet("Popular")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<MostPopularGenresDto>))]
        public IActionResult GetMostPopular()
        {
            var result = _reportRepository.GetMostPopularGenres();
            return Ok(result);
        }

        [HttpGet("{reportId}")]
        [ProducesResponseType(200, Type = typeof(Book))]  
        [ProducesResponseType(400)]

        public IActionResult GetReport(int reportId)
        {
            if (!_reportRepository.ReportExists(reportId))
                return NotFound();

            var report = _mapper.Map<ReportDto>(_reportRepository.GetReport(reportId));

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(report);
        }

        [HttpGet("/librarian/{librarianId}")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<Report>))]
        [ProducesResponseType(400)]
        public IActionResult GetReportsByLibrarian(int librarianId)
        {
            if (!_librarianRepository.LibrarianExists(librarianId)) //Does librarian exist
                return NotFound();

            var reports = _mapper.Map<List<ReportDto>>(_reportRepository.GetReportsByLibrarians(librarianId));

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            return Ok(reports);
        }

        [HttpGet("librarian/{managerId}")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<Report>))]
        [ProducesResponseType(400)]
        public IActionResult GetReportsByManager(int managerId)
        {
            if (!_librarianRepository.LibrarianExists(managerId)) //Does librarian exist
                return NotFound();

            var reports = _mapper.Map<List<ReportDto>>(_reportRepository.GetReportsByLibrarians(managerId));

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            return Ok(reports);
        }

        [HttpPost]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]

        public IActionResult CreateReport([FromBody] ReportDto reportCreate)
        {

            if (reportCreate == null)
                return BadRequest(ModelState);

            // Check if book already exists
            if (_reportRepository.ReportExists(reportCreate.ReportId))
            {
                ModelState.AddModelError("", "Report already exists");
                return StatusCode(422, ModelState);
            }

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var reportMap = _mapper.Map<Report>(reportCreate);

            if (!_reportRepository.CreateReport(reportMap))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }

            return Ok("Successfully Created");
        }

        [HttpPut("{reportId}")]
        [ProducesResponseType(400)]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]

        public IActionResult UpdateReport(int reportId, [FromBody] ReportDto updatedReport)
        {
            if (updatedReport == null)
                return BadRequest(ModelState);

            if (reportId != updatedReport.ReportId)
                return BadRequest(ModelState);

            if (!_reportRepository.ReportExists(reportId))
                return NotFound();
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var reportMap = _mapper.Map<Report>(updatedReport);

            if (!_reportRepository.UpdateReport(reportMap))
            {
                ModelState.AddModelError("", "Something went wrong while updating");
                return StatusCode(500, ModelState);
            }
            return NoContent();
        }

        [HttpDelete("{reportId}")]
        [ProducesResponseType(400)]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]

        public IActionResult DeleteReport(int reportId)
        {
            if (!_reportRepository.ReportExists(reportId))
            {
                return NotFound();
            }

            var reportToDelete = _reportRepository.GetReport(reportId);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!_reportRepository.DeleteReport(reportToDelete))
            {
                ModelState.AddModelError("", "Something went wrong deleting Report");
            }

            return Ok("Deleted Successfullly");
        }
    }
}
