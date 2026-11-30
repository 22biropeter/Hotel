using System.ComponentModel.DataAnnotations;

namespace Hotel.Models
{
    public class RoomType
    {
        public int Id { get; set; }
        [Required]
        [StringLength(50)]
        public string Name { get; set; }
        [Range(1,10)]
        [Required]
        public int Capacity { get; set; }
        [Required]
        [Range(1,int.MaxValue)]
        public double PricePerNight { get; set; }
        public string? Description { get; set; }

        public IList<Room> Rooms { get; set; }
    }
}
