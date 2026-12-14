using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using Hotel.Models;

namespace Hotel.DTOs.RoomTypeDTOs
{
    [ModelMetadataType(typeof(RoomType))]
    public class RoomTypePostDTO
    {
        public string Name { get; set; }
        public int Capacity { get; set; }
        public double PricePerNight { get; set; }
        public string? Description { get; set; }

        public static RoomType ToRoomType(RoomTypePostDTO roomType)
        {
            return new RoomType
            {
                Name = roomType.Name,
                Capacity = roomType.Capacity,
                PricePerNight = roomType.PricePerNight,
                Description = roomType.Description
            };
        }
    }
}

