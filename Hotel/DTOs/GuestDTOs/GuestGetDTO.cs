using Hotel.Models;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Hotel.DTOs.GuestDTOs
{
    [ModelMetadataType(typeof(Guest))]
    public class GuestGetDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string? Phone { get; set; }
        public DateTime RegisteredAt { get; set; }

        public static GuestGetDTO FromGuest(Guest guest)
        {
            return new GuestGetDTO
            {
                Id = guest.Id,
                Name = guest.Name,
                Email = guest.Email,
                Phone = guest.Phone,
                RegisteredAt = guest.RegisteredAt
            };
        }
    }
}
