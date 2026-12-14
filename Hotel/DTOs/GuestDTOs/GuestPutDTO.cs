using Hotel.Models;
using System.ComponentModel.DataAnnotations;

namespace Hotel.DTOs.GuestDTOs
{
    public class GuestPutDTO
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string? Phone { get; set; }
        public DateTime RegisteredAt { get; set; }

        public static void SetGuest(Guest guestOld, GuestPutDTO guestNew)
        {
            guestOld.Name = guestNew.Name;
            guestOld.Email = guestNew.Email;
            guestOld.Phone = guestNew.Phone;
            guestOld.RegisteredAt = guestNew.RegisteredAt;
        }
    }
}
