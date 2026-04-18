using System.Collections.Immutable;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication2.Controllers;

[ApiController]
[Route("api/[controller]")]

public class RoomsController : Controller
{
    public static List<Room> Rooms { get; set; } = new List<Room>
    {
        new Room 
        { 
            Id = 6, Name = "LAB1", BuildingCode = "C", 
            Floor = 2, Capacity = 12, HasProjector = true, IsActive = true 
        },
        new Room 
        { 
            Id = 1, Name = "LAB2", BuildingCode = "A", 
            Floor = 1, Capacity = 15, HasProjector = false, IsActive = true 
        },
        new Room 
        { 
            Id = 2, Name = "LAB3", BuildingCode = "A", 
            Floor = 2, Capacity = 50, HasProjector = true, IsActive = true 
        },
        new Room 
        { 
            Id = 3, Name = "LAB4", BuildingCode = "B", 
            Floor = 0, Capacity = 20, HasProjector = true, IsActive = true 
        },
        new Room 
        { 
            Id = 4, Name = "LAB5", BuildingCode = "B", 
            Floor = 1, Capacity = 10, HasProjector = false, IsActive = false 
        },
        new Room 
        { 
            Id = 5, Name = "LAB6", BuildingCode = "C", 
            Floor = 5, Capacity = 100, HasProjector = true, IsActive = true 
        }
    };

[HttpGet]
    public IActionResult GetAllRooms(int? minCapacity, bool? hasProjector, bool? activeOnly)
    {
        var rooms = Rooms.AsQueryable();

        if (minCapacity.HasValue)
        {
            rooms = rooms.Where(r => r.Capacity >= minCapacity.Value);
            
        }

        if (hasProjector.HasValue)
        {
            rooms = rooms.Where(r => r.HasProjector == hasProjector.Value);
            
        }

        if (activeOnly.HasValue)
        {
            rooms = rooms.Where(r => r.IsActive == activeOnly.Value);
            
        }



        return Ok(rooms.ToList());

    }

    [HttpGet("{id}")]
    public IActionResult GetRoomWithId(int id)
    {
        var room = Rooms.FirstOrDefault(r => r.Id == id);
        if (room == null)
        {
            return NotFound();
        }
        else
        {
            return Ok(room);
        }
    }

    [HttpGet("building/{buildingCode}")]
    public IActionResult GetRoomsByBuilding(string buildingCode)
    {
        var res = from r in Rooms
            where r.BuildingCode == buildingCode
            select r;

        res = res.ToList().AsQueryable();
        
        if (res.Any())
        {
            return Ok(res);
        }else
        {
            return NotFound();
        }
    }

    [HttpPost]
    public IActionResult CreateRoom([FromBody] Room newRoom)
    {
       
        int newId = Rooms.Any() ? Rooms.Max(r => r.Id) + 1 : 1;
        
        newRoom.Id = newId;
        
        Rooms.Add(newRoom);
        
        return CreatedAtAction(nameof(GetRoomWithId), new { id = newRoom.Id }, newRoom);
        
    }

    [HttpPut("{id}")]
    public IActionResult UpdateRoom(int id,[FromBody] Room updatedRoom)
    {
     
        if (id != updatedRoom.Id && updatedRoom.Id != 0) 
        {
            return BadRequest("ID mismatch");
        }
        
        var RoomWithThisId = Rooms.FirstOrDefault(r => r.Id == id);
     
        if (RoomWithThisId == null)
        {
            return NotFound();
        }

        RoomWithThisId.Name = updatedRoom.Name;
        RoomWithThisId.BuildingCode = updatedRoom.BuildingCode;
        RoomWithThisId.Floor = updatedRoom.Floor;
        RoomWithThisId.Capacity = updatedRoom.Capacity;
        RoomWithThisId.IsActive = updatedRoom.IsActive;
        RoomWithThisId.HasProjector = updatedRoom.HasProjector;
        
        
        return Ok(RoomWithThisId);
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteRoom(int id)
    {
        var room = Rooms.FirstOrDefault(r => r.Id == id);
        if (room == null) return NotFound();

        bool hasReservations = ReservationsController.Reservations.Any(res => res.RoomId == id);
    
        if (hasReservations)
        {
            return Conflict("Cannot delete room: it has existing reservations.");
        }

        Rooms.Remove(room);
        return NoContent();
    }

}


