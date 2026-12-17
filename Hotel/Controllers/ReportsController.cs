using Hotel.Data;
using Hotel.DTOs.GuestDTOs;
using Hotel.DTOs.Reports;
using Hotel.DTOs.RoomDTOs;
using Hotel.DTOs.RoomTypeDTOs;
using Hotel.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Route("api/[controller]")]
[ApiController]
public class ReportsController : ControllerBase
{
    private readonly HotelDbContext _context;

    public ReportsController(HotelDbContext context)
    {
        _context = context;
    }

    [HttpGet("occupancy")]
    public async Task<ActionResult<IEnumerable<OccupancyReport>>> GetOccupancy(
    [FromQuery] DateTime? reportDate = null)
    {
        reportDate = reportDate ?? DateTime.Now;

        var roomTypeCounts = await _context.RoomTypes
            .AsNoTracking()
            .Select(roomType => new
            {
                RoomType = roomType,
                TotalRoomCount = roomType.Rooms.Count(),
                OccupiedRoomCount = roomType.Rooms.Count(room => room.Bookings.Any(booking =>
                    booking.Status != EStatus.Cancelled
                    && booking.CheckIn <= reportDate
                    && booking.CheckOut > reportDate))
            }).ToListAsync();

        List<OccupancyReport> roomTypes = roomTypeCounts.Select(counts => new OccupancyReport
        {
            RoomType = RoomTypeGetDTO.FromRoomType(counts.RoomType),
            TotalRoomCount = counts.TotalRoomCount,
            AvailableRoomCount = counts.TotalRoomCount - counts.OccupiedRoomCount,
            OccupiedRoomCount = counts.OccupiedRoomCount,
        }).ToList();

        return roomTypes;
    }

    [HttpGet("income")]
    public async Task<ActionResult<IncomeReport>> GetIncome(
    [FromQuery] DateTime? startDate,
    [FromQuery] DateTime? endDate)
    {
        if (!startDate.HasValue || !endDate.HasValue)
        {
            return BadRequest("Both startDate and endDate are required.");
        }

        if (startDate > endDate)
        {
            return BadRequest("Start date must be on or before end date.");
        }

        var totalIncome = await _context.Bookings
            .AsNoTracking()
            .Where(booking => booking.Status != EStatus.Cancelled
                && booking.CheckIn >= startDate
                && booking.CheckIn <= endDate)
            .SumAsync(booking => booking.TotalPrice);

        return new IncomeReport
        {
            StartDate = startDate.Value,
            EndDate = endDate.Value,
            TotalIncome = totalIncome,
        };
    }

    [HttpGet("ratings")]
    public async Task<ActionResult<IEnumerable<RoomRatingReport>>> GetRoomRatings()
    {
        List<Room> rooms = await _context.Rooms
            .AsNoTracking()
            .Include(room => room.RoomType)
            .ToListAsync();

        var ratingSummaries = await _context.Reviews
            .AsNoTracking()
            .GroupBy(review => review.Booking.RoomId)
            .Select(group => new
            {
                RoomId = group.Key,
                AverageRating = group.Average(review => review.Rating),
                ReviewCount = group.Count()
            })
            .ToDictionaryAsync(summary => summary.RoomId);

        List<RoomRatingReport> reports = rooms.Select(room =>
        {
            ratingSummaries.TryGetValue(room.Id, out var summary);

            return new RoomRatingReport
            {
                Room = RoomGetDTO.FromRoom(room),
                AverageRating = summary?.AverageRating,
                ReviewCount = summary?.ReviewCount ?? 0,
            };
        }).ToList();

        return reports;
    }

    [HttpGet("top-guests")]
    public async Task<ActionResult<IEnumerable<TopGuestReport>>> GetTopGuests(
    [FromQuery] int? limit = null)
    {
        if (limit.HasValue && limit < 1)
        {
            return BadRequest("Limit must be at least 1.");
        }

        var topGuests = await _context.Guests
            .AsNoTracking()
            .Select(guest => new
            {
                Guest = guest,
                BookingCount = guest.Bookings.Count(booking => booking.Status != EStatus.Cancelled),
                TotalSpent = guest.Bookings
                    .Where(booking => booking.Status != EStatus.Cancelled)
                    .Sum(booking => booking.TotalPrice)
            })
            .OrderByDescending(summary => summary.BookingCount)
            .ThenByDescending(summary => summary.TotalSpent)
            .ThenBy(summary => summary.Guest.Name)
            .ToListAsync();

        if (limit.HasValue)
        {
            topGuests = topGuests.Take(limit.Value).ToList();
        }

        List<TopGuestReport> topGuestReports = topGuests.Select(summary => new TopGuestReport
        {
            Guest = GuestGetDTO.FromGuest(summary.Guest),
            BookingCount = summary.BookingCount,
            TotalSpent = summary.TotalSpent
        }).ToList();

        return topGuestReports;
    }
}

