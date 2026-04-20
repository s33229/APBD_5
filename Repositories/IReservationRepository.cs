using APBD_5.Models;

namespace APBD_5.Repositories;

public interface IReservationRepository
{
    void AddReservation(Reservation reservation);
    public IEnumerable<Reservation> GetAll();
    public Reservation GetById(int id);
    public IEnumerable<Reservation> GetReservationsByRoomId(int roomId);
    void RemoveReservationById(int id);
    void UpdateReservation(int id, Reservation reservation);
}