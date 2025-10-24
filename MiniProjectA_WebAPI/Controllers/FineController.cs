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
    public class FineController : Controller
    {
        private readonly IFineRepository _fineRepository;
        private readonly ILoanRepository _loanRepository;
        private readonly IMapper _mapper;

        public FineController(IFineRepository fineRepository, IMapper mapper, ILoanRepository loanRepository)
        {
            _fineRepository = fineRepository;
            _mapper = mapper;
            _loanRepository = loanRepository;
        }

        [HttpGet]
        [ProducesResponseType(200, Type = typeof(IEnumerable<Fine>))]

        public IActionResult GetFines()
        {
            var fines = _mapper.Map<List<FineDto>>(_fineRepository.GetFinesRead());

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            return Ok(fines);
        }

        [HttpGet("{fineId}")]
        [ProducesResponseType(200, Type = typeof(Fine))]
        [ProducesResponseType(400)]

        public IActionResult GetFine(int fineId)
        {
            if (!_fineRepository.FineExists(fineId))
                return NotFound();

            var fine = _mapper.Map<FineDto>(_fineRepository.GetFineRead(fineId));

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(fine);
        }

        [HttpGet("loan/{loanId}")]
        [ProducesResponseType(200, Type = typeof(Fine))]
        [ProducesResponseType(400)]
        public IActionResult GetFinesByLoan(int loanId)
        {
         //   var fine = _mapper.Map<List<FineDto>>(_fineRepository.GetFinesByLoanRead(loanId));
            var fine = _mapper.Map<FineDto>(_fineRepository.GetFinesByLoanRead(loanId));
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(fine);
        }

        [HttpGet("unpaid")]
        [ProducesResponseType(200, Type = typeof(Fine))]
        [ProducesResponseType(400)]

        public IActionResult GetUnpaidFines()
        {
            var fine = _mapper.Map<List<FineDto>>(_fineRepository.GetUnpaidFines());

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(fine);
        }


        [HttpGet("member/{memberId}")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<Fine>))]
        [ProducesResponseType(400)]
        public IActionResult GetLoansByMember(int memberId)
        {

            var fines = _mapper.Map<List<FineDto>>(_fineRepository.GetFinesByMemberRead(memberId));

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            return Ok(fines);

        }




        [HttpPost]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]

        public IActionResult CreateFine([FromBody] FineDto fineCreate)
        {

            if (fineCreate == null)
                return BadRequest(ModelState);

            // Check if fine already exists
            if (_fineRepository.FineExists(fineCreate.FineId))
            {
                ModelState.AddModelError("", "Fine already exists");
                return StatusCode(422, ModelState);
            }

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var fineMap = _mapper.Map<Fine>(fineCreate);

            if (!_fineRepository.CreateFine(fineMap))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }

            return Ok("Successfully Created");
        }


        [HttpPut("{fineId}")]
        [ProducesResponseType(400)]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]

        public IActionResult UpdateFine(int fineId, [FromBody] FineDto updatedFine)
        {
            if (updatedFine == null)
                return BadRequest(ModelState);

            if (fineId != updatedFine.FineId)
                return BadRequest(ModelState);

            if (!_fineRepository.FineExists(fineId))
                return NotFound();
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var fineMap = _mapper.Map<Fine>(updatedFine);

            if (!_fineRepository.UpdateFine(fineMap))
            {
                ModelState.AddModelError("", "Something went wrong while updating");
                return StatusCode(500, ModelState);
            }
            return NoContent();
        }

        [HttpDelete("{fineId}")]
        [ProducesResponseType(400)]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]

        public IActionResult DeleteFine(int fineId)
        {
            if (!_fineRepository.FineExists(fineId))
            {
                return NotFound();
            }

            var fineToDelete = _fineRepository.GetFine(fineId);
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!_fineRepository.DeleteFine(fineToDelete))
            {
                ModelState.AddModelError("", "Something went wrong deleting fine");
            }

            return Ok("Deleted Successfullly");
        }


    }
}
