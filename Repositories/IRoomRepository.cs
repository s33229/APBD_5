using APBD_5.Models;

namespace APBD_5.Repositories;

public interface IRoomRepository
{
    IEnumerable<Room> GetAll();
    Room GetById(int id);
    void AddRoom(Room room);
    public IEnumerable<Room> GetByBuildingCode(string buildingCode);
    void RemoveRoomById(int id);
    void UpdateRoom(int id, Room room);
}