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
    public class ReservationController : Controller
    {
        private readonly IReservationRepository _reservationRepository;
        //  private readonly IAuthorRepository _authorRepository;
        private readonly IMapper _mapper;
        public ReservationController(IReservationRepository reservationRepository, IMapper mapper)
        {
            _reservationRepository = reservationRepository;
            _mapper = mapper;
        }

        [HttpGet]
        //[ProducesResponseType(200, Type = typeof(IEnumerable<Reservation>))]
        [ProducesResponseType(200, Type = typeof(IEnumerable<ReservationDto>))]

        public IActionResult GetReservations()
        {
            //var reservationss = _mapper.Map<List<ReservationDto>>(_reservationRepository.GetReservationts());
            var reservationss = _mapper.Map<List<ReservationDto>>(_reservationRepository.GetReservationts());
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            return Ok(reservationss);
        }

        [HttpGet("member/{memberId}")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<Reservation>))]
        [ProducesResponseType(400)]
        public IActionResult GetReservationByMember(int memberId)
        {

            var reservations = _mapper.Map<List<ReservationDto>>(_reservationRepository.GetReservationsByMember(memberId));

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            return Ok(reservations);
        }


        [HttpGet("{reservationId}")]
        [ProducesResponseType(200, Type = typeof(Reservation))]
        [ProducesResponseType(400)]

        public IActionResult GetReservation(int reservationId)
        {
            if (!_reservationRepository.ReservationExists(reservationId))
                return NotFound();

            var reservation = _mapper.Map<ReservationDto>(_reservationRepository.GetReservation(reservationId));

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(reservation);
        }

        [HttpGet("activereservations")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<Reservation>))]
        [ProducesResponseType(400)]
        public IActionResult GetActiveReservations()
        {

            var reservations = _mapper.Map<List<ReservationDto>>(_reservationRepository.GetActiveReservations());

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            return Ok(reservations);
        }


        [HttpGet("collectedreservations")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<Reservation>))]
        [ProducesResponseType(400)]
        public IActionResult GetCollectedReservations()
        {

            var reservations = _mapper.Map<List<ReservationDto>>(_reservationRepository.GetCollectedReservations());

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            return Ok(reservations);
        }

        [HttpGet("expiredreservations")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<Reservation>))]
        [ProducesResponseType(400)]
        public IActionResult GetExpiredReservations()
        {

            var reservations = _mapper.Map<List<ReservationDto>>(_reservationRepository.GetExpiredReservations());

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            return Ok(reservations);
        }
        [HttpGet("cancellledreservations")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<Reservation>))]
        [ProducesResponseType(400)]
        public IActionResult GetCancelledReservations()
        {

            var reservations = _mapper.Map<List<ReservationDto>>(_reservationRepository.GetCancelledReservations());

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            return Ok(reservations);
        }

        [HttpPost]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]

        public IActionResult CreateReservation([FromBody] ReservationDto reservationCreate)
        {

            if (reservationCreate == null)
                return BadRequest(ModelState);

            // Check if reservation already exists
            if (_reservationRepository.ReservationExists(reservationCreate.ReservationId))
            {
                ModelState.AddModelError("", "Reservation already exists");
                return StatusCode(422, ModelState);
            }

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var reservationMap = _mapper.Map<Reservation>(reservationCreate);

            if (!_reservationRepository.CreateReservation(reservationMap))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }

            return Ok("Successfully Created");
        }

        [HttpPut("{reservationId}")]
        [ProducesResponseType(400)]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]

        public IActionResult UpdateReservation(int reservationId, [FromBody] ReservationDto updatedReservation)
        {
            if (updatedReservation == null)
                return BadRequest(ModelState);

            if (reservationId != updatedReservation.ReservationId)
                return BadRequest(ModelState);

            if (!_reservationRepository.ReservationExists(reservationId))
                return NotFound();
         //   if(!_reservationRepository.GetReservationts)
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var reservationMap = _mapper.Map<Reservation>(updatedReservation);

            if (!_reservationRepository.UpdateReservation(reservationMap))
            {
                ModelState.AddModelError("", "Something went wrong while updating");
                return StatusCode(500, ModelState);
            }
            return NoContent();
        }

        [HttpDelete("{reservationId}")]
        [ProducesResponseType(400)]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]

        public IActionResult DeleteBook(int reservationId)
        {
            if (!_reservationRepository.ReservationExists(reservationId))
            {
                return NotFound();
            }

            var reservationToDelete = _reservationRepository.GetReservation(reservationId);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!_reservationRepository.DeleteReservationt(reservationToDelete))
            {
                ModelState.AddModelError("", "Something went wrong deleting book");
            }

            return Ok("Deleted Successfullly");
        }




    }
}
