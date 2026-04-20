using APBD_5.Enums;
using APBD_5.Models;

namespace APBD_5.Services;

public interface IReservationService
{
    void AddReservation(Reservation reservation);
    public IEnumerable<Reservation> GetFiltered(DateOnly? date, ReservationStatus? status, int? roomId);
    Reservation GetReservationById(int id);
    void RemoveReservationById(int id);
    void UpdateReservation(int id, Reservation reservation);
}