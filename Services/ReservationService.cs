using APBD_5.Enums;
using APBD_5.Exceptions;
using APBD_5.Models;
using APBD_5.Repositories;

namespace APBD_5.Services;

public class ReservationService(IReservationRepository reservationRepository, IRoomRepository roomRepository) : IReservationService
{

    private readonly IReservationRepository _reservationRepository = reservationRepository;
    private readonly IRoomRepository _roomRepository = roomRepository;

    public void AddReservation(Reservation reservation)
    {
        Room room = _roomRepository.GetById(reservation.RoomId);

        if (!room.IsActive) throw new RoomCurrentlyInactive();

        if (_reservationRepository.GetAll().Any(
                r => r.RoomId == room.Id &&
                r.Date == reservation.Date &&
                r.Status != ReservationStatus.CANCELLED &&
                reservation.StartTime < r.EndTime &&
                reservation.EndTime > r.StartTime))
        {
            throw new ReservationsOverlapping();
        }

        _reservationRepository.AddReservation(reservation);

    }

    public IEnumerable<Reservation> GetFiltered(DateOnly? date, ReservationStatus? status, int? roomId)
    {
        IEnumerable<Reservation> result = _reservationRepository.GetAll();

        if (date.HasValue)
        {
            result = result.Where(e => e.Date == date);
        }

        if (status.HasValue)
        {
            result = result.Where(e => e.Status == status);
        }

        if (roomId.HasValue)
        {
            result = result.Where(e => e.RoomId == roomId);
        }

        return result;
    }

    public Reservation GetReservationById(int id)
    {
        return _reservationRepository.GetById(id);
    }

    public void RemoveReservationById(int id)
    {
        _reservationRepository.RemoveReservationById(id);
    }

    public void UpdateReservation(int id, Reservation reservation)
    {
        reservation.Id = id;

        Room room = _roomRepository.GetById(reservation.RoomId);

        if (!room.IsActive) throw new RoomCurrentlyInactive();

        if (_reservationRepository.GetAll().Any(
                r => r.Id != reservation.Id &&
                r.RoomId == room.Id &&
                r.Date == reservation.Date &&
                r.Status != ReservationStatus.CANCELLED &&
                reservation.StartTime < r.EndTime &&
                reservation.EndTime > r.StartTime))
        {
            throw new ReservationsOverlapping();
        }


        _reservationRepository.UpdateReservation(id, reservation);
    }
}