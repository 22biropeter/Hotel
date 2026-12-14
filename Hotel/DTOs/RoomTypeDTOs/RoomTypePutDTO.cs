using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using Hotel.Models;

namespace Hotel.DTOs.RoomTypeDTOs
{
    [ModelMetadataType(typeof(RoomType))]
    public class RoomTypePutDTO
    {
        public string Name { get; set; }
        public int Capacity { get; set; }
        public double PricePerNight { get; set; }
        public string? Description { get; set; }

        public static void SetRoomType(RoomType roomOld, RoomTypePutDTO roomNew)
        {
            roomOld.Name = roomNew.Name;
            roomOld.Capacity = roomNew.Capacity;
            roomOld.PricePerNight = roomNew.PricePerNight;
            roomOld.Description = roomNew.Description;
        }
    }
}
