using MiniProjectA_WebAPI.Dto;
using MiniProjectA_WebAPI.Models;

namespace MiniProjectA_WebAPI.Interface
{
    public interface IReservationRepository
    {
        //Get Methods
        ICollection<ReservationDto> GetReservationts();
     //   ICollection<Reservation> GetReservationts();
        ICollection<Reservation> GetReservationsByMember(int memberId);
        ICollection<Reservation> GetActiveReservations();
        ICollection<Reservation> GetCollectedReservations();
        ICollection<Reservation> GetExpiredReservations();
        ICollection<Reservation> GetCancelledReservations();

        Reservation GetReservation(int id);


        bool ReservationExists(int ReservationId);

        //Create Methods

        bool CreateReservation(Reservation reservation);
        bool Save();

        //Update Method
        bool UpdateReservation(Reservation reservation);

        //Delete Method
        bool DeleteReservationt(Reservation reservation);
    }
}
