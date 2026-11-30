
using System.ComponentModel.DataAnnotations;

namespace Hotel.Models
{
    public class Review
    {
        public int Id { get; set; }
        [Required]
        public int BookingId { get; set; }
        [Required]
        [Range(1, 5)]
        public int Rating { get; set; }
        public string? Comment { get; set; }
        [Required]
        public DateTime CreatedAt { get; set; }

        public Booking Booking { get; set; }
    }
}
