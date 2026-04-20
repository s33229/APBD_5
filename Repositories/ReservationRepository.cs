using APBD_5.Exceptions;
using APBD_5.Models;

namespace APBD_5.Repositories;

public class ReservationRepository : IReservationRepository
{
    private static List<Reservation> _reservations = [
            new Reservation { Id = 101, RoomId = 1, OrganizerName = "Alice Smith", Topic = "Daily Standup", Date = new DateOnly(2026, 4, 21), StartTime = new TimeOnly(9, 0, 0), EndTime = new TimeOnly(9, 30, 0), Status = Enums.ReservationStatus.CONFIRMED },
            new Reservation { Id = 102, RoomId = 2, OrganizerName = "Bob Jones", Topic = "Client Pitch", Date = new DateOnly(2026, 4, 21), StartTime = new TimeOnly(10, 0, 0), EndTime = new TimeOnly(11, 30, 0), Status = Enums.ReservationStatus.CONFIRMED },
            new Reservation { Id = 103, RoomId = 4, OrganizerName = "Charlie Brown", Topic = "All Hands Meeting", Date = new DateOnly(2026, 4, 22), StartTime = new TimeOnly(13, 0, 0), EndTime = new TimeOnly(14, 0, 0), Status = Enums.ReservationStatus.PLANNED },
            new Reservation { Id = 104, RoomId = 3, OrganizerName = "Diana Prince", Topic = "1-on-1", Date = new DateOnly(2026, 4, 22), StartTime = new TimeOnly(14, 0, 0), EndTime = new TimeOnly(15, 0, 0), Status = Enums.ReservationStatus.CONFIRMED },
            new Reservation { Id = 105, RoomId = 1, OrganizerName = "Eve Davis", Topic = "Code Review", Date = new DateOnly(2026, 4, 23), StartTime = new TimeOnly(10, 0, 0), EndTime = new TimeOnly(11, 0, 0), Status = Enums.ReservationStatus.CANCELLED },
            new Reservation { Id = 106, RoomId = 7, OrganizerName = "Frank White", Topic = "Q2 Planning", Date = new DateOnly(2026, 4, 24), StartTime = new TimeOnly(9, 0, 0), EndTime = new TimeOnly(12, 0, 0), Status = Enums.ReservationStatus.PLANNED },
            new Reservation { Id = 107, RoomId = 8, OrganizerName = "Grace Lee", Topic = "Design Sync", Date = new DateOnly(2026, 4, 24), StartTime = new TimeOnly(13, 30, 0), EndTime = new TimeOnly(14, 30, 0), Status = Enums.ReservationStatus.CONFIRMED },
            new Reservation { Id = 108, RoomId = 2, OrganizerName = "Henry Ford", Topic = "Marketing Strategy", Date = new DateOnly(2026, 4, 25), StartTime = new TimeOnly(11, 0, 0), EndTime = new TimeOnly(12, 30, 0), Status = Enums.ReservationStatus.CONFIRMED },
            new Reservation { Id = 109, RoomId = 9, OrganizerName = "Ivy Chen", Topic = "Security Audit", Date = new DateOnly(2026, 4, 25), StartTime = new TimeOnly(15, 0, 0), EndTime = new TimeOnly(16, 0, 0), Status = Enums.ReservationStatus.PLANNED },
            new Reservation { Id = 110, RoomId = 10, OrganizerName = "Jack Black", Topic = "Quick Chat", Date = new DateOnly(2026, 4, 26), StartTime = new TimeOnly(10, 15, 0), EndTime = new TimeOnly(10, 45, 0), Status = Enums.ReservationStatus.CONFIRMED },
            new Reservation { Id = 111, RoomId = 1, OrganizerName = "Alice Smith", Topic = "Architecture Review", Date = new DateOnly(2026, 4, 27), StartTime = new TimeOnly(14, 0, 0), EndTime = new TimeOnly(15, 30, 0), Status = Enums.ReservationStatus.PLANNED },
            new Reservation { Id = 112, RoomId = 3, OrganizerName = "Diana Prince", Topic = "Interviews", Date = new DateOnly(2026, 4, 28), StartTime = new TimeOnly(9, 0, 0), EndTime = new TimeOnly(12, 0, 0), Status = Enums.ReservationStatus.CONFIRMED },
            new Reservation { Id = 113, RoomId = 4, OrganizerName = "Charlie Brown", Topic = "Workshop", Date = new DateOnly(2026, 4, 29), StartTime = new TimeOnly(9, 0, 0), EndTime = new TimeOnly(17, 0, 0), Status = Enums.ReservationStatus.CANCELLED },
            new Reservation { Id = 114, RoomId = 6, OrganizerName = "Eve Davis", Topic = "Pair Programming", Date = new DateOnly(2026, 4, 29), StartTime = new TimeOnly(13, 0, 0), EndTime = new TimeOnly(15, 0, 0), Status = Enums.ReservationStatus.CONFIRMED },
            new Reservation { Id = 115, RoomId = 8, OrganizerName = "Grace Lee", Topic = "Retrospective", Date = new DateOnly(2026, 4, 30), StartTime = new TimeOnly(16, 0, 0), EndTime = new TimeOnly(17, 0, 0), Status = Enums.ReservationStatus.PLANNED },
            new Reservation { Id = 116, RoomId = 2, OrganizerName = "Bob Jones", Topic = "Onboarding", Date = new DateOnly(2026, 5, 1), StartTime = new TimeOnly(10, 0, 0), EndTime = new TimeOnly(11, 0, 0), Status = Enums.ReservationStatus.CONFIRMED },
            new Reservation { Id = 117, RoomId = 7, OrganizerName = "Frank White", Topic = "Town Hall Prep", Date = new DateOnly(2026, 5, 2), StartTime = new TimeOnly(14, 0, 0), EndTime = new TimeOnly(15, 0, 0), Status = Enums.ReservationStatus.PLANNED },
            new Reservation { Id = 118, RoomId = 9, OrganizerName = "Ivy Chen", Topic = "Vendor Meeting", Date = new DateOnly(2026, 5, 3), StartTime = new TimeOnly(11, 30, 0), EndTime = new TimeOnly(12, 30, 0), Status = Enums.ReservationStatus.CANCELLED },
            new Reservation { Id = 119, RoomId = 10, OrganizerName = "Jack Black", Topic = "Brainstorming", Date = new DateOnly(2026, 5, 4), StartTime = new TimeOnly(15, 0, 0), EndTime = new TimeOnly(16, 30, 0), Status = Enums.ReservationStatus.CONFIRMED },
            new Reservation { Id = 120, RoomId = 1, OrganizerName = "Alice Smith", Topic = "Project Kickoff", Date = new DateOnly(2026, 5, 5), StartTime = new TimeOnly(9, 30, 0), EndTime = new TimeOnly(10, 30, 0), Status = Enums.ReservationStatus.PLANNED }
        ];


    public IEnumerable<Reservation> GetAll()
    {
        return _reservations.ToList();
    }

    public Reservation GetById(int id)
    {
        try
        {
            return _reservations.First(e => e.Id == id);
        }
        catch
        {
            throw new ReservationWithThisIdDoesNotExist();
        }
    }

    public IEnumerable<Reservation> GetReservationsByRoomId(int roomId)
    {

        IEnumerable<Reservation> reservations = _reservations.Where(e => e.RoomId == roomId);

        if (!reservations.Any()) throw new ReservationWithSuchRoomIdDoesNotExist();

        return reservations;
    }

    public void RemoveReservationById(int id)
    {
        int numOfElements = _reservations.RemoveAll(e => e.Id == id);
        if (numOfElements == 0) throw new ReservationWithThisIdDoesNotExist();
    }

    public void UpdateReservation(int id, Reservation reservation)
    {
        int index = _reservations.FindIndex(r => r.Id == id);

        if (index != -1)
        {
            reservation.Id = _reservations[index].Id;
            _reservations[index] = reservation;
        }
        else
        {
            throw new ReservationWithThisIdDoesNotExist();
        }
    }

    public void AddReservation(Reservation reservation)
    {
        if (_reservations.Exists(e => e.Id == reservation.Id))
        {
            throw new ReservationWithThisIdAlreadyExists();
        }

        if (reservation.Id == 0)
        {
            int nextId = _reservations.Max(e => e.Id) + 1;
            reservation.Id = nextId;
        }

        _reservations.Add(reservation);
    }
}
