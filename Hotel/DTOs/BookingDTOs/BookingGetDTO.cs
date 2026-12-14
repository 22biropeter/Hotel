using Hotel.Models;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using Hotel.DTOs.RoomDTOs;
using Hotel.DTOs.GuestDTOs;

namespace Hotel.DTOs.BookingDTOs
{
    [ModelMetadataType(typeof(Booking))]
    public class BookingGetDTO
    {
        public int Id { get; set; }
        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }
        public int NumberOfGuests { get; set; }
        public EStatus Status { get; set; }
        public double TotalPrice { get; set; }
        public DateTime CreatedAt { get; set; }
        public GuestGetDTO Guest { get; set; }
        public RoomGetDTO Room { get; set; }

        public static BookingGetDTO FromBooking(Booking booking)
        {
            return new BookingGetDTO
            {
                Id = booking.Id,
                CheckIn = booking.CheckIn,
                CheckOut = booking.CheckOut,
                NumberOfGuests = booking.NumberOfGuests,
                Status = booking.Status,
                TotalPrice = booking.TotalPrice,
                CreatedAt = booking.CreatedAt,
                Room = RoomGetDTO.FromRoom(booking.Room),
                Guest = GuestGetDTO.FromGuest(booking.Guest)
            };
        }
    }
}
