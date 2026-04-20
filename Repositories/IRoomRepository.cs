using APBD_5.Models;

namespace APBD_5.Repositories;

public interface IRoomRepository
{
    IEnumerable<Room> GetAll();
    Room GetById(int id);
    IEnumerable<Room> GetActiveRooms();

    void AddRoom(Room room);
    public IEnumerable<Room> GetByBuildingCode(string buildingCode);
    void RemoveRoomById(int id);
    void UpdateRoom(int id, Room room);
}