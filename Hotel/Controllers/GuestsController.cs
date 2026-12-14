using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Hotel.Models;
using Hotel.Data;
using Hotel.DTOs;
using Hotel.DTOs.GuestDTOs;

[Route("api/[controller]")]
[ApiController]
public class GuestsController : ControllerBase
{
    private readonly HotelDbContext _context;
    public GuestsController(HotelDbContext context)
    {
        _context = context;
    }

    // GET: api/Guest
    [HttpGet]
    public async Task<ActionResult<IEnumerable<GuestGetDTO>>> GetGuest()
    {
        var guests = await _context.Guests
            .AsNoTracking()
            .ToListAsync();

        return guests.Select(GuestGetDTO.FromGuest).ToList();
    }

    // GET: api/Guest/5
    [HttpGet("{id}")]
    public async Task<ActionResult<GuestGetDTO>> GetGuest(int id)
    {
        var guest = await _context.Guests
            .AsNoTracking()
            .SingleOrDefaultAsync(guest => guest.Id == id);

        if (guest == null)
        {
            return NotFound();
        }

        return GuestGetDTO.FromGuest(guest);
    }

    [HttpGet("paged")]
    public async Task<ActionResult<PagedResultDTO<GuestGetDTO>>> GetGuest(
    [FromQuery] int page = 1,
    [FromQuery] int size = 5)
    {
        var guests = await _context.Guests
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync();

        if (guests.Count == 0)
        {
            return NotFound();
        }

        var totalCount = await _context.Guests.CountAsync();
        var totalPages = (int)Math.Ceiling((double)totalCount / size);

        return new PagedResultDTO<GuestGetDTO>
        {
            Items = guests.Select(GuestGetDTO.FromGuest).ToList(),
            Page = page,
            PageSize = size,
            TotalCount = totalCount,
        };
    }

    // PUT: api/Guest/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutGuest(int id, GuestPutDTO guest)
    {
        var existingGuest = await _context.Guests.FindAsync(id);

        if (existingGuest == null)
        {
            return NotFound();
        }

        if (await _context.Guests.AnyAsync(g => g.Email == guest.Email && g.Id != id))
        {
            return Conflict($"Guest with email {guest.Email} already exists.");
        }

        GuestPutDTO.SetGuest(existingGuest, guest);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!GuestExists(id))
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

    // POST: api/Guest
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Guest>> PostGuest(GuestPostDTO guest)
    {
        if (await _context.Guests.AnyAsync(g => g.Email == guest.Email))
        {
            return Conflict($"Guest with email {guest.Email} already exists.");
        }

        var newGuest = GuestPostDTO.ToGuest(guest);

        _context.Guests.Add(newGuest);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetGuest", new { id = newGuest.Id }, newGuest);
    }

    // DELETE: api/Guest/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteGuest(int? id)
    {
        var guest = await _context.Guests.FindAsync(id);
        if (guest == null)
        {
            return NotFound();
        }

        _context.Guests.Remove(guest);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool GuestExists(int? id)
    {
        return _context.Guests.Any(e => e.Id == id);
    }
}
