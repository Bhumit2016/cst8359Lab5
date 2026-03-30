using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Lab5_Api.Data;
using Lab5_Api.DTOs;
using Lab5_Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lab5_Api.Controllers
{
    [ApiController]
    [Route("api/events")] // required :contentReference[oaicite:9]{index=9}
    public class EventsController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public EventsController(ApplicationDbContext db)
        {
            _db = db;
        }

        // GET /api/events
        [HttpGet]
        public async Task<ActionResult<List<EventDto>>> GetAll()
        {
            var events = await _db.Events
                .Include(e => e.Attendees)
                .ToListAsync();

            var result = events.Select(ToEventDto).ToList();
            return Ok(result);
        }

        // GET /api/events/{id}
        [HttpGet("{id:int}")]
        public async Task<ActionResult<EventDto>> GetById(int id)
        {
            var ev = await _db.Events
                .Include(e => e.Attendees)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (ev == null) return NotFound();

            return Ok(ToEventDto(ev));
        }

        // POST /api/events
        [HttpPost]
        public async Task<ActionResult<EventDto>> Create([FromBody] CreateEventDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var ev = new Event
            {
                Title = dto.Title,
                Description = dto.Description,
                Date = dto.Date,
                Location = dto.Location
            };

            _db.Events.Add(ev);
            await _db.SaveChangesAsync();

            // 201 + Location header
            return CreatedAtAction(nameof(GetById), new { id = ev.Id }, ToEventDto(ev));
        }

        // PUT /api/events/{id}
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateEventDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var ev = await _db.Events.FindAsync(id);
            if (ev == null) return NotFound();

            ev.Title = dto.Title;
            ev.Description = dto.Description;
            ev.Date = dto.Date;
            ev.Location = dto.Location;

            await _db.SaveChangesAsync();

            return NoContent(); // 204
        }

        // DELETE /api/events/{id}
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var ev = await _db.Events.FindAsync(id);
            if (ev == null) return NotFound();

            _db.Events.Remove(ev);
            await _db.SaveChangesAsync();

            return NoContent(); // 204 (cascade delete happens) :contentReference[oaicite:10]{index=10}
        }

        // POST /api/events/{eventId}/attendees (Register)
        [HttpPost("{eventId:int}/attendees")]
        public async Task<ActionResult<AttendeeDto>> RegisterAttendee(int eventId, [FromBody] RegisterAttendeeDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var ev = await _db.Events.FindAsync(eventId);
            if (ev == null) return NotFound();

            var attendee = new Attendee
            {
                Name = dto.Name,
                Email = dto.Email,
                EventId = eventId
            };

            _db.Attendees.Add(attendee);
            await _db.SaveChangesAsync();

            // 201 Created
            return CreatedAtAction(nameof(GetById), new { id = eventId }, ToAttendeeDto(attendee));
        }

        // DELETE /api/events/{eventId}/attendees/{attendeeId} (Unregister)
        [HttpDelete("{eventId:int}/attendees/{attendeeId}")]
        public async Task<IActionResult> UnregisterAttendee(int eventId, string attendeeId)
        {
            var ev = await _db.Events.FindAsync(eventId);
            if (ev == null) return NotFound();

            var attendee = await _db.Attendees
                .FirstOrDefaultAsync(a => a.Id == attendeeId && a.EventId == eventId);

            if (attendee == null) return NotFound();

            _db.Attendees.Remove(attendee);
            await _db.SaveChangesAsync();

            return NoContent(); // 204
        }

        // ----- mapping helpers (keeps controller clean) -----
        private static EventDto ToEventDto(Event ev) =>
            new EventDto
            {
                Id = ev.Id,
                Title = ev.Title,
                Description = ev.Description,
                Date = ev.Date,
                Location = ev.Location,
                Attendees = ev.Attendees.Select(ToAttendeeDto).ToList()
            };

        private static AttendeeDto ToAttendeeDto(Attendee a) =>
            new AttendeeDto
            {
                Id = a.Id,
                Name = a.Name,
                Email = a.Email
            };
    }
}