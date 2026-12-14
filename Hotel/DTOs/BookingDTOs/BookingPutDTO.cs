using Hotel.Models;
using System.ComponentModel.DataAnnotations;

namespace Hotel.DTOs.BookingDTOs
{
    public class BookingPutDTO
    {
        public int GuestId { get; set; }
        public int RoomId { get; set; }
        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }
        public int NumberOfGuests { get; set; }
        public EStatus Status { get; set; }
        public double TotalPrice { get; set; }
        public DateTime CreatedAt { get; set; }

        public static void SetBooking(Booking bookingOld, BookingPutDTO bookingNew)
        {
            bookingOld.GuestId = bookingNew.GuestId;
            bookingOld.RoomId = bookingNew.RoomId;
            bookingOld.CheckIn = bookingNew.CheckIn;
            bookingOld.CheckOut = bookingNew.CheckOut;
            bookingOld.NumberOfGuests = bookingNew.NumberOfGuests;
            bookingOld.Status = bookingNew.Status;
            bookingOld.TotalPrice = bookingNew.TotalPrice;
            bookingOld.CreatedAt = bookingNew.CreatedAt;
        }
    }
}
