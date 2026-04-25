namespace APBD3.Controllers;

using Microsoft.AspNetCore.Mvc;
using APBD3.Models;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    public static List<Reservation> Reservations { get; } = new()
    {
        new Reservation { Id = 1, RoomId = 1, OrganizerName = "Anna Kowalska", Topic = "REST", Date = new DateOnly(2026, 5, 10), StartTime = new TimeOnly(10, 0), EndTime = new TimeOnly(12, 0), Status = "confirmed" },
        new Reservation { Id = 2, RoomId = 2, OrganizerName = "Jan Nowak", Topic = "ASP.NET", Date = new DateOnly(2026, 5, 10), StartTime = new TimeOnly(9, 0), EndTime = new TimeOnly(10, 0), Status = "planned" },
        new Reservation { Id = 3, RoomId = 3, OrganizerName = "Ewa Zielinska", Topic = "C#", Date = new DateOnly(2026, 5, 11), StartTime = new TimeOnly(13, 0), EndTime = new TimeOnly(15, 0), Status = "confirmed" },
        new Reservation { Id = 4, RoomId = 4, OrganizerName = "Piotr Malinowski", Topic = "Scrum", Date = new DateOnly(2026, 5, 12), StartTime = new TimeOnly(8, 30), EndTime = new TimeOnly(10, 0), Status = "cancelled" }
    };

    private static int NextReservationId() => Reservations.Count == 0 ? 1 : Reservations.Max(r => r.Id) + 1;

    [HttpGet]
    public IActionResult GetAll([FromQuery] DateOnly? date, [FromQuery] string? status, [FromQuery] int? roomId)
    {
        IEnumerable<Reservation> query = Reservations;

        if (date.HasValue)
            query = query.Where(r => r.Date == date.Value);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(r => r.Status.Equals(status, StringComparison.OrdinalIgnoreCase));

        if (roomId.HasValue)
            query = query.Where(r => r.RoomId == roomId.Value);

        return Ok(query);
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var reservation = Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation == null) return NotFound();
        return Ok(reservation);
    }

    [HttpPost]
    public IActionResult Create([FromBody] Reservation reservation)
    {
        if (reservation.EndTime <= reservation.StartTime)
            return BadRequest("EndTime musi być późniejsze niż StartTime.");

        var room = RoomsController.Rooms.FirstOrDefault(r => r.Id == reservation.RoomId);
        if (room == null)
            return BadRequest("Sala nie istnieje.");

        if (!room.IsActive)
            return BadRequest("Sala jest nieaktywna.");

        var conflict = Reservations.Any(r =>
            r.RoomId == reservation.RoomId &&
            r.Date == reservation.Date &&
            reservation.StartTime < r.EndTime &&
            reservation.EndTime > r.StartTime);

        if (conflict)
            return Conflict("Rezerwacja koliduje czasowo.");

        reservation.Id = NextReservationId();
        Reservations.Add(reservation);

        return CreatedAtAction(nameof(GetById), new { id = reservation.Id }, reservation);
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, [FromBody] Reservation input)
    {
        var reservation = Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation == null) return NotFound();

        if (input.EndTime <= input.StartTime)
            return BadRequest("EndTime musi być późniejsze niż StartTime.");

        var room = RoomsController.Rooms.FirstOrDefault(r => r.Id == input.RoomId);
        if (room == null)
            return BadRequest("Sala nie istnieje.");

        if (!room.IsActive)
            return BadRequest("Sala jest nieaktywna.");

        var conflict = Reservations.Any(r =>
            r.Id != id &&
            r.RoomId == input.RoomId &&
            r.Date == input.Date &&
            input.StartTime < r.EndTime &&
            input.EndTime > r.StartTime);

        if (conflict)
            return Conflict("Rezerwacja koliduje czasowo.");

        reservation.RoomId = input.RoomId;
        reservation.OrganizerName = input.OrganizerName;
        reservation.Topic = input.Topic;
        reservation.Date = input.Date;
        reservation.StartTime = input.StartTime;
        reservation.EndTime = input.EndTime;
        reservation.Status = input.Status;

        return Ok(reservation);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var reservation = Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation == null) return NotFound();

        Reservations.Remove(reservation);
        return NoContent();
    }
}
