using Hotel.Models;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Hotel.DTOs.RoomDTOs
{
    [ModelMetadataType(typeof(Room))]
    public class RoomPutDTO
    {
        public int Number { get; set; }
        public int Floor { get; set; }
        public int RoomTypeId { get; set; }
        public bool IsActive { get; set; }

        public static void SetRoom(Room roomOld, RoomPutDTO roomNew)
        {
            roomOld.Number = roomNew.Number;
            roomOld.Floor = roomNew.Floor;
            roomOld.IsActive = roomNew.IsActive;
            roomOld.RoomTypeId = roomNew.RoomTypeId;
        }
    }
}
