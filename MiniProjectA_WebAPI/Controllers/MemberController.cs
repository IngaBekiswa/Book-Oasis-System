using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniProjectA_WebAPI.Data;
using MiniProjectA_WebAPI.Dto;
using MiniProjectA_WebAPI.Interface;
using MiniProjectA_WebAPI.Models;
using MiniProjectA_WebAPI.Repository;

namespace MiniProjectA_WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MemberController : Controller
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;
         public MemberController(IMemberRepository memberRepository, IMapper mapper )
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
         }

        [HttpGet]
        [ProducesResponseType(200, Type = typeof(IEnumerable<Member>))]

        public IActionResult GetBooks()
        {
            var members = _mapper.Map<List<MemberReadDto>>(_memberRepository.GetMembers());

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            return Ok(members);
        }

        [HttpGet("{memberId}")]
        [ProducesResponseType(200, Type = typeof(Member))]
        [ProducesResponseType(400)]

        public IActionResult GetMember(int memberId)
        {
            if (!_memberRepository.MemberExists(memberId))
                return NotFound();

            var member = _mapper.Map<MemberReadDto>(_memberRepository.GetMember(memberId));

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(member);
        }

        [HttpGet("email")]
        [ProducesResponseType(200, Type = typeof(Member))]
        [ProducesResponseType(400)]

        public IActionResult GetMemberByEmail(string memberEmail)
        {
           //if (!_memberRepository.MemberExistsByEmail(memberEmail))
           //     return NotFound();

            var member = _mapper.Map<MemberReadDto>(_memberRepository.GetMembersByEmail(memberEmail));

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(member);
        }

        //[HttpGet("member/{name}")] /*Do I really need this Function*/
        //[ProducesResponseType(200, Type = typeof(IEnumerable<Member>))]
        //[ProducesResponseType(400)]
        //public IActionResult GetMembersByName(string name)
        //{

        //    var members = _mapper.Map<List< MemberDto>>(_memberRepository.GetMembersByName(name));

        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(ModelState);
        //    }
        //    return Ok(members);
        //}

        [HttpGet("reservation/{memberId}")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<Reservation>))]
        [ProducesResponseType(400)]
        public IActionResult GetMemberReservations(int memberId)
        {

            var reservations = _mapper.Map<List<ReservationDto>>(_memberRepository.GetMemberReservations(memberId));

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            return Ok(reservations);
        }

        [HttpGet("loan/{memberId}")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<Loan>))]
        [ProducesResponseType(400)]
        public IActionResult GetMemberLoans(int memberId)
        {

            var loans = _mapper.Map<List<LoanDto>>(_memberRepository.GetMemberLoans(memberId));

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            return Ok(loans);
        }

        [HttpPost]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]

        public IActionResult CreateMember([FromBody] MemberDto memberCreate)
        {

            if (memberCreate == null)
                return BadRequest(ModelState);

            // Check if member already exists
            if (_memberRepository.MemberExists(memberCreate.MemberId))
            {
                ModelState.AddModelError("", "Member already exists");
                return StatusCode(422, ModelState);
            }

            if (_memberRepository.MemberExistsByEmail(memberCreate.Email))
            {
                ModelState.AddModelError("", "A Member with this email already exists");
                return StatusCode(422, ModelState);
            }

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var memberMap = _mapper.Map<Member>(memberCreate);

            if (!_memberRepository.CreateMember(memberMap))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }

            return Ok("Successfully Created");
        }

        [HttpPost("login")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]

        public IActionResult LoginMember([FromBody] MemberDto memberCreate)
        {

            var members = _memberRepository.GetMembers();
         
            if (members == null)
                return NotFound();

            foreach (var member in members)
            {
                if(member.Email == memberCreate.Email && member.Password == memberCreate.Password)
                {
                    return Ok("Successfully logged in:" + member.Email);
                }
            }
            ModelState.AddModelError("", "Invalid Email or Password");
            return StatusCode(500, ModelState);
        }
 





        [HttpPut("{memberId}")]
        [ProducesResponseType(400)]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]

        public IActionResult UpdateMember(int memberId, [FromBody] MemberReadDto updatedMember)
        {
            if (updatedMember == null)
                return BadRequest(ModelState);

            if (memberId != updatedMember.MemberId)
                return BadRequest(ModelState);

            if (!_memberRepository.MemberExists(memberId))
                return NotFound();
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var memberMap = _mapper.Map<Member>(updatedMember);

            if (!_memberRepository.UpdateMember(memberMap))
            {
                ModelState.AddModelError("", "Something went wrong while updating");
                return StatusCode(500, ModelState);
            }
            return NoContent();
        }

        [HttpDelete("{memberId}")]
        [ProducesResponseType(400)]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]

        public IActionResult DeleteMember(int memberId)
        {
            if (!_memberRepository.MemberExists(memberId))
            {
                return NotFound();
            }

            var memberToDelete = _memberRepository.GetMember(memberId);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!_memberRepository.DeleteMember(memberToDelete))
            {
                ModelState.AddModelError("", "Something went wrong deleting member");
            }

            return Ok("Deleted Successfullly");
        }


    }
}
