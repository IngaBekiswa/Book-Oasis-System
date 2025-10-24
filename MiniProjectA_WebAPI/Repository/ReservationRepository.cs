using Microsoft.EntityFrameworkCore;
using MiniProjectA_WebAPI.Data;
using MiniProjectA_WebAPI.Dto;
using MiniProjectA_WebAPI.Interface;
using MiniProjectA_WebAPI.Models;

namespace MiniProjectA_WebAPI.Repository
{
    public class ReservationRepository: IReservationRepository
    {
        private readonly DataContext _context;
        public ReservationRepository(DataContext context)
        {
            _context = context;
        }

        public bool CreateReservation(Reservation reservation)
        {
           
            var c = _context.BookCopies.Include(b => b.Book).FirstOrDefault(c => c.BookCopyId == reservation.BookCopyId);

            if(c == null || !c.AvailabityStatus)
            {
                return false;
            }

            c.AvailabityStatus = false;
            reservation.BookName = c.Book.Title;
            _context.Reservations.Add(reservation);
         
            return Save();
        }


        public bool DeleteReservationt(Reservation reservation)
        {
            //var reserved = _context.Reservations.FirstOrDefault(d => d.ReservationId == reservation.ReservationId);
            if (reservation == null)
            {
                return false;
            }
            var c = _context.BookCopies.FirstOrDefault(e => e.BookCopyId == reservation.BookCopyId);

            if(c != null)
            {
                c.AvailabityStatus = true;
            }
            _context.Reservations.Remove(reservation);
          
            return Save();
        }

        public ICollection<Reservation> GetActiveReservations()
        {
            return _context.Reservations.Where(c => c.Status == "Active").ToList();
        }

        public ICollection<Reservation> GetCancelledReservations()
        {
            return _context.Reservations.Where(c => c.Status == "Cancelled").ToList();
        }

        public ICollection<Reservation> GetCollectedReservations()
        {
            return _context.Reservations.Where(c => c.Status ==  "Collected").ToList();
        }

        public ICollection<Reservation> GetExpiredReservations()
        {
            return _context.Reservations.Where(c => c.Status == "Expired").ToList();
          //  return _context.Reservations.Where(c => c.ReservationDate < DateTime.Now).ToList();
        }

        public Reservation GetReservation(int id)
        {
            //  return _context.Reservations.Where(b => b.ReservationId == id).FirstOrDefault();   
            return _context.Reservations.Where(b => b.ReservationId == id).Include(c => c.Member).FirstOrDefault();
        
        }

        public ICollection<Reservation> GetReservationsByMember(int memberId)
        {
            return _context.Reservations.Where(d =>  d.MemberId == memberId).ToList();
        }

        public ICollection<ReservationDto> GetReservationts()
        {
            // return _context.Reservations.ToList();
            return _context.Reservations.Include(e => e.Member).Select(e => new ReservationDto
            {
                MemberId = e.MemberId,
                ReservationId = e.ReservationId,
               BookName = e.BookName,
               ReservationDate = e.ReservationDate,
               ExpiryDate = e.ExpiryDate,
               Status = e.Status, 
               MemberName = e.Member.Name,
               BookCopyId = e.BookCopyId

            }).ToList();

        }

        public bool ReservationExists(int ReservationId)
        {
            return _context.Reservations.Any(a => a.ReservationId == ReservationId);
        }

        public bool Save()
        {
            var s = _context.SaveChanges();
            return s > 0 ? true : false;
        }

        public bool UpdateReservation(Reservation reservation)
        {
            _context.Update(reservation);
            return Save();
        }
    }
}
