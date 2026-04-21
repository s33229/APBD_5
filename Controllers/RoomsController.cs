using APBD_5.Exceptions;
using APBD_5.Models;
using APBD_5.Services;
using Microsoft.AspNetCore.Mvc;

namespace APBD_5.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController(IRoomService roomService) : ControllerBase
{
    private readonly IRoomService _roomService = roomService;

    [HttpGet]
    public IActionResult GetFiltered([FromQuery] int? minCapacity, [FromQuery] bool? hasProjector, [FromQuery] bool? activeOnly)
    {
        try
        {
            return Ok(_roomService.GetFiltered(minCapacity, hasProjector, activeOnly));
        }
        catch (Exception)
        {
            return Problem("Something went wrong");
        }
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById([FromRoute] int id)
    {
        try
        {
            return Ok(_roomService.GetRoomById(id));
        }
        catch (RoomWithThisIdDoesntExist)
        {
            return NotFound("Room with this id does not exist");
        }
        catch (Exception)
        {
            return Problem("Something went wrong");
        }
    }

    [HttpGet("building/{buildingCode}")]
    public IActionResult GetByBuildingId([FromRoute] string buildingCode)
    {
        try
        {
            return Ok(_roomService.GetByBuildingCode(buildingCode));
        }
        catch (RoomWithSuchBuildingCodeDoesNotExist)
        {
            return NotFound("Room with such building code does not exist");
        }
        catch (Exception)
        {
            return Problem("Something went wrong");
        }
    }

    [HttpPut("{id:int}")]
    public IActionResult UpdateRoom([FromRoute] int id, [FromBody] Room room)
    {
        try
        {
            _roomService.UpdateRoom(id, room);
            return Ok(room);
        }
        catch (RoomWithThisIdDoesntExist)
        {
            return NotFound("Room with this id does not exist");
        }
        catch (Exception)
        {
            return Problem("Something went wrong");
        }
    }

    [HttpPost]
    public IActionResult AddNewRoom([FromBody] Room room)
    {
        try
        {
            _roomService.AddRoom(room);
            return CreatedAtAction(nameof(GetById), new { id = room.Id }, room);
        }
        catch (RoomWithThisIdAlreadyExists)
        {
            return Conflict("Room with this id alredy exists");
        }
        catch (Exception)
        {
            return Problem("Something went wrong");
        }
    }

    [HttpDelete("{id:int}")]
    public IActionResult DeleteRoomById([FromRoute] int id)
    {
        try
        {
            _roomService.RemoveRoomById(id);
            return NoContent();
        }
        catch (RoomWithThisIdDoesntExist)
        {
            return NotFound("Room with this id does not exist");
        }
        catch (RoomHasPlannedReservations)
        {
            return Conflict("Room has planned reservations");
        }
        catch (Exception)
        {
            return Problem("Something went wrong");
        }
    }
}