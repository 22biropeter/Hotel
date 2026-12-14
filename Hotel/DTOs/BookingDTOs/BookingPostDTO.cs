using Hotel.Models;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Hotel.DTOs.BookingDTOs
{
    [ModelMetadataType(typeof(Booking))]
    public class BookingPostDTO
    {
        public int GuestId { get; set; }
        public int RoomId { get; set; }
        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }
        public int NumberOfGuests { get; set; }
        public EStatus Status { get; set; }
        public double TotalPrice { get; set; }
        public DateTime CreatedAt { get; set; }

        public static Booking ToBooking(BookingPostDTO bookingDTO)
        {
            return new Booking
            {
                GuestId = bookingDTO.GuestId,
                RoomId = bookingDTO.RoomId,
                CheckIn = bookingDTO.CheckIn,
                CheckOut = bookingDTO.CheckOut,
                NumberOfGuests = bookingDTO.NumberOfGuests,
                Status = bookingDTO.Status,
                TotalPrice = bookingDTO.TotalPrice,
                CreatedAt = bookingDTO.CreatedAt
            };
        }
    }
}
