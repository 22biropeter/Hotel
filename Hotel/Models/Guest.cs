using System.ComponentModel.DataAnnotations;

namespace Hotel.Models
{
    public class Guest
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }
        [Required]
        public string Email { get; set; }
        public string? Phone { get; set; }
        [Required]
        public DateTime RegisteredAt { get; set; }
        public IList<Booking> Bookings { get; set; }
    }
}
