using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Hotel.Models;
using Hotel.Data;
using Hotel.DTOs;

[Route("api/[controller]")]
[ApiController]
public class RoomsController : ControllerBase
{
    private readonly HotelDbContext _context;
    public RoomsController(HotelDbContext context)
    {
        _context = context;
    }

    // GET: api/Room
    [HttpGet]
    public async Task<ActionResult<IEnumerable<RoomGetDTO>>> GetRoom()
    {
        return await _context.Rooms.Select(r => new RoomGetDTO
        {
            Id = r.Id,
            Number = r.Number,
            Floor = r.Floor,
            IsActive = r.IsActive,
            RoomType = r.RoomType
        }).ToListAsync();
    }

    // GET: api/Room/5
    [HttpGet("{id}")]
    public async Task<ActionResult<RoomGetDTO>> GetRoom(int id)
    {
        var room = await _context.Rooms.FindAsync(id);

        if (room == null)
        {
            return NotFound();
        }

        return new RoomGetDTO
        {
            Id = room.Id,
            Number = room.Number,
            Floor = room.Floor,
            RoomType = room.RoomType,
            IsActive = room.IsActive,
        };
    }

    [HttpGet("paged")]
    public async Task<ActionResult<IEnumerable<RoomGetDTO>>> GetProducts(
    [FromQuery] int page = 1,
    [FromQuery] int size = 5)
    {
        var rooms = await _context.Rooms
            .Skip((page - 1) * size)
            .Take(size)
            .Select(room => new RoomGetDTO
            {
                Id = room.Id,
                Number = room.Number,
                Floor = room.Floor,
                RoomType = room.RoomType,
                IsActive = room.IsActive,
            })
            .ToListAsync();

        if (rooms.Count == 0)
        {
            return NotFound();
        }

        return rooms;
    }

    // PUT: api/Room/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutRoom(int id, RoomPutDTO room)
    {
        var existingRoom = await _context.Rooms.FindAsync(id);

        if (existingRoom == null)
        {
            return NotFound();
        }

        if (!await _context.RoomTypes.AnyAsync(roomType => roomType.Id == room.RoomTypeId))
        {
            return BadRequest($"Room type with ID {room.RoomTypeId} does not exist.");
        }

        existingRoom.Number = room.Number;
        existingRoom.Floor = room.Floor;
        existingRoom.IsActive = room.IsActive;
        existingRoom.RoomTypeId = room.RoomTypeId;


        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await RoomExistsAsync(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // POST: api/Room
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Room>> PostRoom(RoomPostDTO room)
    {
        if (!await _context.RoomTypes.AnyAsync(roomType => roomType.Id == room.RoomTypeId))
        {
            return BadRequest($"Room type with ID {room.RoomTypeId} does not exist.");
        }

        var newRoom = new Room
        {
            Number = room.Number,
            Floor = room.Floor,
            RoomTypeId = room.RoomTypeId,
            IsActive = room.IsActive
        };

        _context.Rooms.Add(newRoom);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetRoom", new { id = newRoom.Id }, newRoom);
    }

    // DELETE: api/Room/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteRoom(int? id)
    {
        var room = await _context.Rooms.FindAsync(id);
        if (room == null)
        {
            return NotFound();
        }

        _context.Rooms.Remove(room);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private async Task<bool> RoomExistsAsync(int id)
    {
        return await _context.Rooms.AnyAsync(e => e.Id == id);
    }
}
