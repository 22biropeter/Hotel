using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Hotel.Models;
using Hotel.Data;
using Hotel.DTOs;
using Hotel.DTOs.RoomTypeDTOs;

[Route("api/[controller]")]
[ApiController]
public class RoomTypesController : ControllerBase
{
    private readonly HotelDbContext _context;
    public RoomTypesController(HotelDbContext context)
    {
        _context = context;
    }

    // GET: api/RoomType
    [HttpGet]
    public async Task<ActionResult<IEnumerable<RoomTypeGetDTO>>> GetRoomType()
    {
        return await _context.RoomTypes.Select(t => new RoomTypeGetDTO
        {
            Id = t.Id,
            Name = t.Name,
            Description = t.Description,
            Capacity = t.Capacity,
            PricePerNight = t.PricePerNight
        }).ToListAsync();
    }

    // GET: api/RoomType/5
    [HttpGet("{id}")]
    public async Task<ActionResult<RoomTypeGetDTO>> GetRoomType(int id)
    {
        var t = await _context.RoomTypes.FindAsync(id);

        if (t == null)
        {
            return NotFound();
        }

        var roomtype = new RoomTypeGetDTO
        {
            Id = t.Id,
            Name = t.Name,
            Description = t.Description,
            Capacity = t.Capacity,
            PricePerNight = t.PricePerNight
        };


        return roomtype;
    }


    [HttpGet("paged")]
    public async Task<ActionResult<PagedResultDTO<RoomTypeGetDTO>>> GetRoomType(
    [FromQuery] int page = 1,
    [FromQuery] int size = 5)
    {
        var roomTypes = await _context.RoomTypes
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync();

        if (roomTypes.Count == 0)
        {
            return NotFound();
        }

        var totalCount = await _context.RoomTypes.CountAsync();
        var totalPages = (int)Math.Ceiling((double)totalCount / size);

        return new PagedResultDTO<RoomTypeGetDTO>
        {
            Items = roomTypes.Select(RoomTypeGetDTO.FromRoomType).ToList(),
            Page = page,
            PageSize = size,
            TotalCount = totalCount,
        };
    }

    // PUT: api/RoomType/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutRoomType(int? id, RoomTypePutDTO roomtype)
    {
        var existingRoomType = await _context.RoomTypes.FindAsync(id);

        if (existingRoomType == null)
        {
            return NotFound();
        }

        if (_context.RoomTypes.Any(t => t.Name == roomtype.Name && t.Id != id))
        {
            return BadRequest($"A room type with '{roomtype.Name}' name already exists.");
        }

        RoomTypePutDTO.SetRoomType(existingRoomType, roomtype);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!RoomTypeExists(id))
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

    // POST: api/RoomType
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<RoomType>> PostRoomType(RoomTypePostDTO roomTypeDTO)
    {
        if (_context.RoomTypes.Any(t => t.Name == roomTypeDTO.Name))
        {
            return BadRequest($"A room type with '{roomTypeDTO.Name}' name already exists.");
        }

        var roomType = RoomTypePostDTO.ToRoomType(roomTypeDTO);

        _context.RoomTypes.Add(roomType);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetRoomType", new { id = roomType.Id }, roomType);
    }

    // DELETE: api/RoomType/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteRoomType(int? id)
    {
        var roomtype = await _context.RoomTypes.FindAsync(id);
        if (roomtype == null)
        {
            return NotFound();
        }

        _context.RoomTypes.Remove(roomtype);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool RoomTypeExists(int? id)
    {
        return _context.RoomTypes.Any(e => e.Id == id);
    }
}
