namespace APBD3.Controllers;

using Microsoft.AspNetCore.Mvc;
using APBD3.Models;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    public static List<Room> Rooms { get; } = new()
    {
        new Room { Id = 1, Name = "Sala A101", BuildingCode = "A", Floor = 1, Capacity = 20, HasProjector = true, IsActive = true },
        new Room { Id = 2, Name = "Sala A202", BuildingCode = "A", Floor = 2, Capacity = 30, HasProjector = true, IsActive = true },
        new Room { Id = 3, Name = "Lab B204", BuildingCode = "B", Floor = 2, Capacity = 24, HasProjector = true, IsActive = true },
        new Room { Id = 4, Name = "Sala C010", BuildingCode = "C", Floor = 0, Capacity = 12, HasProjector = false, IsActive = true },
        new Room { Id = 5, Name = "Sala C301", BuildingCode = "C", Floor = 3, Capacity = 18, HasProjector = true, IsActive = false }
    };

    private static int NextRoomId() => Rooms.Count == 0 ? 1 : Rooms.Max(r => r.Id) + 1;

    [HttpGet]
    public IActionResult GetAll([FromQuery] int? minCapacity, [FromQuery] bool? hasProjector, [FromQuery] bool? activeOnly)
    {
        IEnumerable<Room> query = Rooms;

        if (minCapacity.HasValue)
            query = query.Where(r => r.Capacity >= minCapacity.Value);

        if (hasProjector.HasValue)
            query = query.Where(r => r.HasProjector == hasProjector.Value);

        if (activeOnly == true)
            query = query.Where(r => r.IsActive);

        return Ok(query);
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var room = Rooms.FirstOrDefault(r => r.Id == id);
        if (room == null) return NotFound();
        return Ok(room);
    }

    [HttpGet("building/{buildingCode}")]
    public IActionResult GetByBuilding(string buildingCode)
    {
        var rooms = Rooms
            .Where(r => r.BuildingCode.Equals(buildingCode, StringComparison.OrdinalIgnoreCase))
            .ToList();

        return Ok(rooms);
    }

    [HttpPost]
    public IActionResult Create([FromBody] Room room)
    {
        if (room.Capacity <= 0) return BadRequest("Capacity musi być większe od zera.");

        room.Id = NextRoomId();
        Rooms.Add(room);

        return CreatedAtAction(nameof(GetById), new { id = room.Id }, room);
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, [FromBody] Room input)
    {
        var room = Rooms.FirstOrDefault(r => r.Id == id);
        if (room == null) return NotFound();
        if (input.Capacity <= 0) return BadRequest("Capacity musi być większe od zera.");

        room.Name = input.Name;
        room.BuildingCode = input.BuildingCode;
        room.Floor = input.Floor;
        room.Capacity = input.Capacity;
        room.HasProjector = input.HasProjector;
        room.IsActive = input.IsActive;

        return Ok(room);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var room = Rooms.FirstOrDefault(r => r.Id == id);
        if (room == null) return NotFound();

        var hasReservations = ReservationsController.Reservations.Any(r => r.RoomId == id);
        if (hasReservations) return Conflict("Nie można usunąć sali z powiązanymi rezerwacjami.");

        Rooms.Remove(room);
        return NoContent();
    }
}
