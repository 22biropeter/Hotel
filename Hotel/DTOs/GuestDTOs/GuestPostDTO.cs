using Hotel.Models;
using System.ComponentModel.DataAnnotations;

namespace Hotel.DTOs.GuestDTOs
{
    public class GuestPostDTO
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string? Phone { get; set; }
        public DateTime RegisteredAt { get; set; }

        public static Guest ToGuest(GuestPostDTO guestPostDTO)
        {
            return new Guest
            {
                Name = guestPostDTO.Name,
                Email = guestPostDTO.Email,
                Phone = guestPostDTO.Phone,
                RegisteredAt = guestPostDTO.RegisteredAt
            };
        }
    }
}
