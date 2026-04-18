using Microsoft.AspNetCore.Mvc;
using WebApplication2.Models;

namespace WebApplication2.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : Controller
{
    public static List<Reservation> Reservations { get; set; } = new List<Reservation>
    {
        new Reservation
        {
            Id = 1, RoomId = 6, OrganizerName = "Jan Kowalski", Topic = "C# Basics",
            Date = new DateTime(2026, 4, 20), StartTime = new TimeSpan(10, 0, 0),
            EndTime = new TimeSpan(12, 0, 0), Status = "confirmed"
        },
        new Reservation
        {
            Id = 2, RoomId = 1, OrganizerName = "Anna Nowak", Topic = "Team Meeting",
            Date = new DateTime(2026, 4, 21), StartTime = new TimeSpan(14, 0, 0),
            EndTime = new TimeSpan(15, 30, 0), Status = "planned"
        }
    };

    [HttpGet]
    public IActionResult GetAllReservations(DateTime? date, string? status, int? roomId)
    {
        var query = Reservations.AsQueryable();

        if (date.HasValue)
        {
            query = query.Where(r => r.Date.Date == date.Value.Date);
        }

        if (!string.IsNullOrEmpty(status))
        {
            query = query.Where(r => r.Status == status);
        }

        if (roomId.HasValue)
        {
            query = query.Where(r => r.RoomId == roomId.Value);
        }

        return Ok(query.ToList());
    }

    [HttpGet("{id}")]
    public IActionResult GetReservationById(int id)
    {
        var reservation = Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation == null)
        {
            return NotFound();
        }
        return Ok(reservation);
    }

    [HttpPost]
    public IActionResult CreateReservation([FromBody] Reservation newRes)
    {
        if (newRes.EndTime <= newRes.StartTime)
        {
            return BadRequest("EndTime must be after StartTime.");
        }

        var room = RoomsController.Rooms.FirstOrDefault(r => r.Id == newRes.RoomId);
        if (room == null)
        {
            return NotFound("Room not found.");
        }
        if (!room.IsActive)
        {
            return BadRequest("Cannot reserve an inactive room.");
        }

        bool hasConflict = Reservations.Any(r => 
            r.RoomId == newRes.RoomId && 
            r.Date.Date == newRes.Date.Date &&
            r.StartTime < newRes.EndTime && 
            newRes.StartTime < r.EndTime);

        if (hasConflict)
        {
            return Conflict("This room is already reserved for the selected time.");
        }

        newRes.Id = Reservations.Any() ? Reservations.Max(r => r.Id) + 1 : 1;
        Reservations.Add(newRes);

        return CreatedAtAction(nameof(GetReservationById), new { id = newRes.Id }, newRes);
    }

    [HttpPut("{id}")]
    public IActionResult UpdateReservation(int id, [FromBody] Reservation updatedRes)
    {
        if (id != updatedRes.Id && updatedRes.Id != 0) return BadRequest("ID mismatch");

        var existingRes = Reservations.FirstOrDefault(r => r.Id == id);
        if (existingRes == null) return NotFound();

        if (updatedRes.EndTime <= updatedRes.StartTime) return BadRequest("Invalid time range.");

        var room = RoomsController.Rooms.FirstOrDefault(r => r.Id == updatedRes.RoomId);
        if (room == null || !room.IsActive) return BadRequest("Room invalid or inactive.");

        bool hasConflict = Reservations.Any(r => 
            r.Id != id &&
            r.RoomId == updatedRes.RoomId && 
            r.Date.Date == updatedRes.Date.Date &&
            r.StartTime < updatedRes.EndTime && 
            updatedRes.StartTime < r.EndTime);

        if (hasConflict) return Conflict("Time slot conflict.");

        existingRes.RoomId = updatedRes.RoomId;
        existingRes.OrganizerName = updatedRes.OrganizerName;
        existingRes.Topic = updatedRes.Topic;
        existingRes.Date = updatedRes.Date;
        existingRes.StartTime = updatedRes.StartTime;
        existingRes.EndTime = updatedRes.EndTime;
        existingRes.Status = updatedRes.Status;

        return Ok(existingRes);
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteReservation(int id)
    {
        var reservation = Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation == null)
        {
            return NotFound();
        }

        Reservations.Remove(reservation);
        return NoContent();
    }
}