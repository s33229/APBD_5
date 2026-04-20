using APBD_5.Models;

namespace APBD_5.Services;

public interface IRoomService
{
    public IEnumerable<Room> GetAllRooms();
    public Room GetRoomById(int id);
    public IEnumerable<Room> GetByBuildingCode(string buildingCode);
    public IEnumerable<Room> GetFiltered(int? minCapacity, bool? hasProjector, bool? activeOnly);
    public void AddRoom(Room room);
    public void RemoveRoomById(int id);
    public void UpdateRoom(int id, Room room);
}