using Hotel.Models;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Hotel.DTOs.RoomTypeDTOs
{
    [ModelMetadataType(typeof(RoomType))]
    public class RoomTypeGetDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Capacity { get; set; }
        public double PricePerNight { get; set; }
        public string? Description { get; set; }

        public static RoomTypeGetDTO FromRoomType(RoomType roomType)
        {
            return new RoomTypeGetDTO
            {
                Id = roomType.Id,
                Name = roomType.Name,
                Capacity = roomType.Capacity,
                Description = roomType.Description,
                PricePerNight = roomType.PricePerNight,
            };
        }
    }
}
