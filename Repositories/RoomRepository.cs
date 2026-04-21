using APBD_5.Exceptions;
using APBD_5.Models;

namespace APBD_5.Repositories;

public class RoomRepository : IRoomRepository
{
    private static List<Room> _rooms = [
            new Room { Id = 1, Name = "Turing", BuildingCode = "A", Floor = 1, Capacity = 10, HasProjector = true, IsActive = true },
            new Room { Id = 2, Name = "Lovelace", BuildingCode = "A", Floor = 1, Capacity = 30, HasProjector = true, IsActive = true },
            new Room { Id = 3, Name = "Hopper", BuildingCode = "B", Floor = 2, Capacity = 8, HasProjector = false, IsActive = true },
            new Room { Id = 4, Name = "Dijkstra", BuildingCode = "B", Floor = 2, Capacity = 50, HasProjector = true, IsActive = true },
            new Room { Id = 5, Name = "Knuth", BuildingCode = "C", Floor = 3, Capacity = 12, HasProjector = true, IsActive = false },
            new Room { Id = 6, Name = "Berners-Lee", BuildingCode = "C", Floor = 3, Capacity = 6, HasProjector = false, IsActive = true },
            new Room { Id = 7, Name = "Babbage", BuildingCode = "A", Floor = 4, Capacity = 100, HasProjector = true, IsActive = true },
            new Room { Id = 8, Name = "Shannon", BuildingCode = "B", Floor = 1, Capacity = 20, HasProjector = true, IsActive = true },
            new Room { Id = 9, Name = "Von Neumann", BuildingCode = "C", Floor = 2, Capacity = 15, HasProjector = true, IsActive = true },
            new Room { Id = 10, Name = "Torvalds", BuildingCode = "A", Floor = 2, Capacity = 4, HasProjector = false, IsActive = true }
    ];

    public void AddRoom(Room room)
    {
        if (_rooms.Exists(e => e.Id == room.Id))
        {
            throw new RoomWithThisIdAlreadyExists();
        }

        if (!room.Id.HasValue)
        {
            int nextId = _rooms.Max(e => e.Id.GetValueOrDefault(0)) + 1;
            room.Id = nextId;
        }

        _rooms.Add(room);
    }

    public IEnumerable<Room> GetActiveRooms()
    {
        return _rooms.Where(e => e.IsActive == true);
    }

    public IEnumerable<Room> GetAll()
    {
        return _rooms.ToList();
    }

    public Room GetById(int id)
    {
        try
        {
            return _rooms.First(e => e.Id == id);
        }
        catch
        {
            throw new RoomWithThisIdDoesntExist();
        }
    }

    public void RemoveRoomById(int id)
    {
        int numOfElements = _rooms.RemoveAll(e => e.Id == id);
        if (numOfElements == 0) throw new RoomWithThisIdDoesntExist();
    }

    public void UpdateRoom(int id, Room room)
    {
        int index = _rooms.FindIndex(r => r.Id == id);

        if (index != -1)
        {
            room.Id = _rooms[index].Id;
            _rooms[index] = room;
        }
        else
        {
            throw new RoomWithThisIdDoesntExist();
        }
    }

    public IEnumerable<Room> GetByBuildingCode(string buildingCode)
    {
        IEnumerable<Room> rooms = _rooms.Where(e => e.BuildingCode == buildingCode);

        if (!rooms.Any()) throw new RoomWithSuchBuildingCodeDoesNotExist();

        return rooms;
    }
}