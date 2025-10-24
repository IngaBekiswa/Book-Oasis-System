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
    public class LoanController : Controller
    {
        private readonly ILoanRepository _loanRepository;
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;

        public LoanController(ILoanRepository loanRepository, IMapper mapper, IMemberRepository memberRepository)
        {
            _loanRepository = loanRepository;
            _mapper = mapper;
            _memberRepository = memberRepository;
        }

        [HttpGet]
        [ProducesResponseType(200, Type = typeof(IEnumerable<Loan>))]

        public IActionResult GetLoans()
        {
            var loans = _mapper.Map<List<LoanDto>>(_loanRepository.GetLoans());

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            return Ok(loans);
        }

        [HttpGet("{loanId}")]
        [ProducesResponseType(200, Type = typeof(Loan))]
        [ProducesResponseType(400)]

        public IActionResult GetLoan(int loanId)
        {
            if (!_loanRepository.LoanExists(loanId))
                return NotFound();

            var loan = _mapper.Map<LoanDto>(_loanRepository.GetLoanRead(loanId));

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(loan);
        }

        [HttpGet("activeloans")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<Loan>))]

        public IActionResult GetActiveLoans()
        {
            var loans = _mapper.Map<List<LoanDto>>(_loanRepository.GetActiveLoansRead());

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            return Ok(loans);
        }

        [HttpGet("lateloans")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<Loan>))]
        public IActionResult GetLateLoans()
        {

            var loans = _mapper.Map<List<LoanDto>>(_loanRepository.GetLateLoansRead());

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            return Ok(loans);
        }

        [HttpGet("member/{memberId}")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<Loan>))]
        [ProducesResponseType(400)]
        public IActionResult GetLoansByMember(int memberId)
        {

            var books = _mapper.Map<List<LoanDto>>(_loanRepository.GetLoansByMemberRead(memberId));

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            return Ok(books);

        }

        [HttpPost]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]

        public IActionResult CreateLoan([FromBody] LoanDto loanCreate)
        {

            if (loanCreate == null)
                return BadRequest(ModelState);

            // Check if book already exists
            if (_loanRepository.LoanExists(loanCreate.LoanId))
            {
                ModelState.AddModelError("", "Loan already exists");
                return StatusCode(422, ModelState);
            }

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var loanMap = _mapper.Map<Loan>(loanCreate);


            if (!_loanRepository.CreateLoan(loanMap))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }

            return Ok("Successfully Created");
        }

        [HttpPut("{loanId}")]
        [ProducesResponseType(400)]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]

        public IActionResult UpdateLoan(int loanId, [FromBody] LoanDto updatedLoan)
        {
            if (updatedLoan == null)
                return BadRequest(ModelState);

            if (loanId != updatedLoan.LoanId)
                return BadRequest(ModelState);

            if (!_loanRepository.LoanExists(loanId))
                return NotFound();
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var loanMap = _mapper.Map<Loan>(updatedLoan);

            if (!_loanRepository.UpdateLoan(loanMap))
            {
                ModelState.AddModelError("", "Something went wrong while updating");
                return StatusCode(500, ModelState);
            }
            return NoContent();
        }


        [HttpDelete("{loanId}")]
        [ProducesResponseType(400)]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]

        public IActionResult DeleteLoan(int loanId)
        {
            if (!_loanRepository.LoanExists(loanId))
            {
                return NotFound();
            }

            var loanToDelete = _loanRepository.GetLoan(loanId);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!_loanRepository.DeleteLoan(loanToDelete))
            {
                ModelState.AddModelError("", "Something went wrong deleting loan");
            }

            return Ok("Deleted Successfullly");
        }
    }
}
