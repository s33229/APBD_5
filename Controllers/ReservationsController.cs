using APBD_5.Enums;
using APBD_5.Exceptions;
using APBD_5.Models;
using APBD_5.Services;
using Microsoft.AspNetCore.Mvc;

namespace APBD_5.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController(IReservationService reservationService) : ControllerBase
{
    private readonly IReservationService _reservationService = reservationService;

    [HttpGet]
    public IActionResult GetFiltered([FromQuery] DateOnly? date, [FromQuery] ReservationStatus? status, [FromQuery] int? roomId)
    {
        try
        {
            return Ok(_reservationService.GetFiltered(date, status, roomId));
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
            return Ok(_reservationService.GetReservationById(id));
        }
        catch (ReservationWithThisIdDoesNotExist)
        {
            return NotFound("Reservation with this id does not exist");
        }
        catch (Exception)
        {
            return Problem("Something went wrong");
        }
    }

    [HttpPut("{id:int}")]
    public IActionResult UpdateReservation([FromRoute] int id, [FromBody] Reservation reservation)
    {
        try
        {
            _reservationService.UpdateReservation(id, reservation);
            return Ok(reservation);
        }
        catch (RoomWithThisIdDoesntExist)
        {
            return BadRequest("Room with such id does not exist");
        }
        catch (RoomCurrentlyInactive)
        {
            return BadRequest("Room is not active");
        }
        catch (ReservationWithThisIdAlreadyExists)
        {
            return Conflict("Reservation with this id alredy exists");
        }
        catch (ReservationWithThisIdDoesNotExist)
        {
            return Conflict("Reservation with this id does not exists");
        }
        catch (ReservationsOverlapping)
        {
            return Conflict("New reservation is overlapping with another reservation");
        }
        catch (Exception e)
        {
            return Problem("Something went wrong " + e.Message);
        }
    }

    [HttpPost]
    public IActionResult AddNewReservation([FromBody] Reservation reservation)
    {
        try
        {
            _reservationService.AddReservation(reservation);
            return CreatedAtAction(nameof(GetById), new { id = reservation.Id }, reservation);
        }
        catch (RoomWithThisIdDoesntExist)
        {
            return BadRequest("Room with such id does not exist");
        }
        catch (RoomCurrentlyInactive)
        {
            return BadRequest("Room is not active");
        }
        catch (ReservationWithThisIdAlreadyExists)
        {
            return Conflict("Reservation with this id alredy exists");
        }
        catch (ReservationsOverlapping)
        {
            return Conflict("New reservation is overlapping with another reservation");
        }
        catch (Exception)
        {
            return Problem("Something went wrong");
        }
    }

    [HttpDelete("{id:int}")]
    public IActionResult DeleteReservationById([FromRoute] int id)
    {
        try
        {
            _reservationService.RemoveReservationById(id);
            return NoContent();
        }
        catch (ReservationWithThisIdDoesNotExist)
        {
            return NotFound("Reservation with this id does not exist");
        }
        catch (Exception)
        {
            return Problem("Something went wrong");
        }
    }
}