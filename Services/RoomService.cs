using APBD_5.Exceptions;
using APBD_5.Models;
using APBD_5.Repositories;

namespace APBD_5.Services;

public class RoomService(IRoomRepository roomRepository, IReservationRepository reservationRepository) : IRoomService
{
    private readonly IRoomRepository _roomRepository = roomRepository;
    private readonly IReservationRepository _reservationRepository = reservationRepository;

    public IEnumerable<Room> GetAllRooms()
    {
        return _roomRepository.GetAll();
    }

    public IEnumerable<Room> GetByBuildingCode(string buildingCode)
    {
        return _roomRepository.GetByBuildingCode(buildingCode);
    }

    public IEnumerable<Room> GetFiltered(int? minCapacity, bool? hasProjector, bool? activeOnly)
    {
        IEnumerable<Room> result = _roomRepository.GetAll();

        if (minCapacity.HasValue)
        {
            result = result.Where(e => e.Capacity >= minCapacity);
        }

        if (activeOnly.HasValue && activeOnly == true)
        {
            result = result.Where(e => e.IsActive == true);
        }

        if (hasProjector.HasValue)
        {
            result = result.Where(e => e.HasProjector == hasProjector);
        }

        return result;
    }

    public Room GetRoomById(int id)
    {
        return _roomRepository.GetById(id);
    }

    public void AddRoom(Room room)
    {
        room.Id = 0;
        _roomRepository.AddRoom(room);
    }

    public void RemoveRoomById(int id)
    {

        if (_reservationRepository.GetAll().Any(e => e.RoomId == id && e.Status != Enums.ReservationStatus.CANCELLED))
        {
            throw new RoomHasPlannedReservations();
        }

        _roomRepository.RemoveRoomById(id);
    }

    public void UpdateRoom(int id, Room room)
    {
        _roomRepository.UpdateRoom(id, room);
    }
}