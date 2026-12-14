using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Hotel.Models;
using Hotel.Data;
using Hotel.DTOs;
using Hotel.DTOs.ReviewDTOs;

[Route("api/[controller]")]
[ApiController]
public class ReviewsController : ControllerBase
{
    private readonly HotelDbContext _context;
    public ReviewsController(HotelDbContext context)
    {
        _context = context;
    }

    // GET: api/Review
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ReviewGetDTO>>> GetReview()
    {
        var reviews = await _context.Reviews
            .Include(review => review.Booking)
                .ThenInclude(booking => booking.Room)
                    .ThenInclude(room => room.RoomType)
            .AsNoTracking()
            .ToListAsync();

        return reviews.Select(ReviewGetDTO.FromReview).ToList();
    }

    // GET: api/Review/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ReviewGetDTO>> GetReview(int id)
    {
        var review = await _context.Reviews
            .Include(review => review.Booking)
                .ThenInclude(booking => booking.Room)
                    .ThenInclude(room => room.RoomType)
            .AsNoTracking()
            .SingleOrDefaultAsync(review => review.Id == id);

        if (review == null)
        {
            return NotFound();
        }

        return ReviewGetDTO.FromReview(review);
    }

    [HttpGet("paged")]
    public async Task<ActionResult<PagedResultDTO<ReviewGetDTO>>> GetReview(
    [FromQuery] int page = 1,
    [FromQuery] int size = 5)
    {
        var reviews = await _context.Reviews
            .Include(review => review.Booking)
                .ThenInclude(booking => booking.Room)
                    .ThenInclude(room => room.RoomType)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync();

        if (reviews.Count == 0)
        {
            return NotFound();
        }

        var totalCount = await _context.Reviews.CountAsync();
        var totalPages = (int)Math.Ceiling((double)totalCount / size);

        return new PagedResultDTO<ReviewGetDTO>
        {
            Items = reviews.Select(ReviewGetDTO.FromReview).ToList(),
            Page = page,
            PageSize = size,
            TotalCount = totalCount,
        };
    }

    // PUT: api/Review/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutReview(int? id, ReviewPutDTO reviewDTO)
    {

        var review = await _context.Reviews.FindAsync(id);

        if (review == null)
        {
            return NotFound();
        }

        if (!await _context.Bookings.AnyAsync(b => b.Id == review.BookingId))
        {
            return BadRequest($"Booking with ID {review.BookingId} does not exist.");
        }

        ReviewPutDTO.SetReview(review, reviewDTO);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!ReviewExists(id))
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

    // POST: api/Review
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Review>> PostReview(ReviewPostDTO reviewDTO)
    {

        var review = ReviewPostDTO.ToReview(reviewDTO);

        _context.Reviews.Add(review);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetReview", new { id = review.Id }, review);
    }

    // DELETE: api/Review/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteReview(int? id)
    {
        var review = await _context.Reviews.FindAsync(id);
        if (review == null)
        {
            return NotFound();
        }

        _context.Reviews.Remove(review);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool ReviewExists(int? id)
    {
        return _context.Reviews.Any(e => e.Id == id);
    }
}
