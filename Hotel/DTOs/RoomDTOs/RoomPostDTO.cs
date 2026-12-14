using Hotel.Models;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Hotel.DTOs.RoomDTOs
{
    [ModelMetadataType(typeof(Room))]
    public class RoomPostDTO
    {
        public int Number { get; set; }
        public int Floor { get; set; }
        public int RoomTypeId { get; set; }
        public bool IsActive { get; set; }

        public static Room ToRoom(RoomPostDTO roomPostDTO)
        {
            return new Room
            {
                Number = roomPostDTO.Number,
                Floor = roomPostDTO.Floor,
                RoomTypeId = roomPostDTO.RoomTypeId,
                IsActive = roomPostDTO.IsActive
            };
        }
    }
}
