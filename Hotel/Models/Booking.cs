using System.ComponentModel.DataAnnotations;

namespace Hotel.Models
{
    public enum EStatus
    {
        Pending,
        Confirmed,
        CheckedIn,
        CheckedOut,
        Cancelled,
    }

    public class Booking
    {
        public int Id { get; set; }
        [Required]
        public int GuestId { get; set; }
        [Required]
        public int RoomId { get; set; }
        [Required]
        public DateTime CheckIn { get; set; }
        [Required]
        public DateTime CheckOut { get; set; }
        [Required]
        [Range(1,int.MaxValue)]
        public int NumberOfGuests { get; set; }
        [Required]
        public EStatus Status { get; set; }
        [Required]
        [Range(1,int.MaxValue)]
        public double TotalPrice { get; set; }
        [Required]
        public DateTime CreatedAt { get; set; }

        public Guest Guest { get; set; }
        public Room Room { get; set; }

        public Review? Review { get; set; }
    }
}
