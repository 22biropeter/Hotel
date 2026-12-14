using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Hotel.Models;
using Hotel.Data;
using Hotel.DTOs;
using Hotel.DTOs.RoomDTOs;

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
        var rooms = await _context.Rooms
            .Include(room => room.RoomType)
            .AsNoTracking()
            .ToListAsync();

        return rooms.Select(RoomGetDTO.FromRoom).ToList();
    }

    // GET: api/Room/5
    [HttpGet("{id}")]
    public async Task<ActionResult<RoomGetDTO>> GetRoom(int id)
    {
        var room = await _context.Rooms
            .Include(room => room.RoomType)
            .AsNoTracking()
            .SingleOrDefaultAsync(room => room.Id == id);

        if (room == null)
        {
            return NotFound();
        }

        return RoomGetDTO.FromRoom(room);
    }

    [HttpGet("paged")]
    public async Task<ActionResult<PagedResultDTO<RoomGetDTO>>> GetRoom(
    [FromQuery] int page = 1,
    [FromQuery] int size = 5,
    [FromQuery] DateTime? checkIn = null,
    [FromQuery] DateTime? checkOut = null,
    [FromQuery] int? capacity = null)
    {
        if (page < 1 || size < 1)
        {
            return BadRequest("page and size must be greater than zero.");
        }

        if (checkIn.HasValue != checkOut.HasValue)
        {
            return BadRequest("checkIn and checkOut must be provided together.");
        }

        if (checkIn.HasValue && checkIn >= checkOut)
        {
            return BadRequest("checkIn must be earlier than checkOut.");
        }

        if (capacity.HasValue && capacity < 0)
        {
            return BadRequest("capacity cannot be negative.");
        }

        var roomsQuery = _context.Rooms
            .Include(room => room.RoomType)
            .AsNoTracking()
            .AsQueryable();

        if (checkIn.HasValue && checkOut.HasValue)
        {
            roomsQuery = roomsQuery.Where(room => room.IsActive
                && !room.Bookings.Any(booking =>
                    booking.Status != EStatus.Cancelled
                    && booking.CheckIn < checkOut.Value
                    && booking.CheckOut > checkIn.Value));
        }

        if (capacity.HasValue)
        {
            roomsQuery = roomsQuery.Where(room => room.RoomType.Capacity >= capacity.Value);
        }

        var totalCount = await roomsQuery.CountAsync();
        var rooms = await roomsQuery
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync();

        if (rooms.Count == 0)
        {
            return NotFound();
        }

        var totalPages = (int)Math.Ceiling((double)totalCount / size);

        return new PagedResultDTO<RoomGetDTO>
        {
            Items = rooms.Select(RoomGetDTO.FromRoom).ToList(),
            Page = page,
            PageSize = size,
            TotalCount = totalCount,
        };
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

        if (await _context.Rooms.AnyAsync(r => r.Number == room.Number && r.Id != id))
        {
            return Conflict($"Room number {room.Number} already exists.");
        }

        RoomPutDTO.SetRoom(existingRoom, room);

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

        if (await _context.Rooms.AnyAsync(r => r.Number == room.Number))
        {
            return Conflict($"Room number {room.Number} already exists.");
        }

        var newRoom = RoomPostDTO.ToRoom(room);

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
