using Hotel.Data;
using Hotel.DTOs;
using Hotel.DTOs.BookingDTOs;
using Hotel.DTOs.GuestDTOs;
using Hotel.DTOs.ReviewDTOs;
using Hotel.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Hotel.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingsController : ControllerBase
    {
        private readonly HotelDbContext _context;

        public BookingsController(HotelDbContext context)
        {
            _context = context;
        }

        // GET: api/Bookings
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookingGetDTO>>> GetBookings()
        {
            var bookings = await _context.Bookings
                .Include(b => b.Guest)
                .Include(b => b.Room)
                .ThenInclude(r => r.RoomType)
                .AsNoTracking()
                .ToListAsync();

            return bookings.Select(BookingGetDTO.FromBooking).ToList();
        }

        // GET: api/Bookings/5
        [HttpGet("{id}")]
        public async Task<ActionResult<BookingGetDTO>> GetBooking(int id)
        {
            var booking = await _context.Bookings
                .Include(b => b.Guest)
                .Include(b => b.Room)
                .ThenInclude(r => r.RoomType)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null)
            {
                return NotFound();
            }

            return BookingGetDTO.FromBooking(booking);
        }

        [HttpGet("paged")]
        public async Task<ActionResult<PagedResultDTO<BookingGetDTO>>> GetBooking(
        [FromQuery] int page = 1,
        [FromQuery] int size = 5,
        [FromQuery] int? status = null,
        [FromQuery] int? guest = null,
        [FromQuery] int? room = null,
        [FromQuery] DateTime? checkIn = null,
        [FromQuery] DateTime? checkOut = null)
        {
            var bookings = await _context.Bookings
                .Include(b => b.Guest)
                .Include(b => b.Room)
                .ThenInclude(r => r.RoomType)
                .Skip((page - 1) * size)
                .Take(size)
                .Where(b => b.Status == (EStatus?)status || status == null)
                .Where(b => b.Guest.Id == guest || guest == null)
                .Where(b => b.Room.Id == room || room == null)
                .Where(b => b.CheckIn >= checkIn || checkIn == null)
                .Where(b => b.CheckOut <= checkOut || checkOut == null)
                .ToListAsync();

            if (bookings.Count == 0)
            {
                return NotFound();
            }

            var totalCount = bookings.Count();
            var totalPages = (int)Math.Ceiling((double)totalCount / size);

            return new PagedResultDTO<BookingGetDTO>
            {
                Items = bookings.Select(BookingGetDTO.FromBooking).ToList(),
                Page = page,
                PageSize = size,
                TotalCount = totalCount,
            };
        }

        // POST: api/Bookings
        [HttpPost]
        public async Task<ActionResult<Booking>> PostBooking(BookingPostDTO bookingDTO)
        {
            if (bookingDTO.CheckIn >= bookingDTO.CheckOut)
            {
                ModelState.AddModelError(nameof(bookingDTO.CheckOut), "Check-out must be later than Check-in.");
                return ValidationProblem(ModelState);
            }

            if (!_context.Guests.Any(g=>g.Id == bookingDTO.GuestId))
            {
                return BadRequest($"Guest with ID {bookingDTO.GuestId} does not exist.");
            }

            if (!_context.Rooms.Any(r => r.Id == bookingDTO.RoomId))
            {
                return BadRequest($"Room with ID {bookingDTO.RoomId} does not exist.");
            }

            var booking = BookingPostDTO.ToBooking(bookingDTO);

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetBooking", new { id = booking.Id }, booking);
        }

        // PUT: api/Bookings/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutBooking(int id, BookingPutDTO bookingDTO)
        {

            if (bookingDTO == null)
            {
                return NotFound();
            }

            if (bookingDTO.CheckIn >= bookingDTO.CheckOut)
            {
                ModelState.AddModelError(nameof(bookingDTO.CheckOut), "Check-out must be later than Check-in.");
                return ValidationProblem(ModelState);
            }

            if (!_context.Bookings.Any(b=>b.Id == id))
            {
                return BadRequest($"Booking with ID {id} does not exist.");
            }

            if (!await _context.Rooms.AnyAsync(r => r.Id == bookingDTO.RoomId))
            {
                return BadRequest($"Room with ID {bookingDTO.RoomId} does not exist.");
            }

            if (!await _context.Guests.AnyAsync(g => g.Id == bookingDTO.GuestId))
            {
                return BadRequest($"Guest with ID {bookingDTO.GuestId} does not exist.");
            }

            var booking = await _context.Bookings.FindAsync(id);

            BookingPutDTO.SetBooking(booking, bookingDTO);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BookingExists(id))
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

        // DELETE: api/Bookings/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBooking(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null)
            {
                return NotFound();
            }

            _context.Bookings.Remove(booking);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool BookingExists(int? id)
        {
            return _context.Bookings.Any(e => e.Id == id);
        }
    }
}