using Hotel.DTOs.RoomTypeDTOs;
using Hotel.Models;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Hotel.DTOs.RoomDTOs
{
    [ModelMetadataType(typeof(Room))]
    public class RoomGetDTO
    {
        public int Id { get; set; }
        public int Number { get; set; }
        public int Floor { get; set; }
        public bool IsActive { get; set; }
        public RoomTypeGetDTO RoomType { get; set; }

        public static RoomGetDTO FromRoom(Room room)
        {
            return new RoomGetDTO
            {
                Id = room.Id,
                Number = room.Number,
                Floor = room.Floor,
                IsActive = room.IsActive,
                RoomType = RoomTypeGetDTO.FromRoomType(room.RoomType)
            };
        }
    }
}
