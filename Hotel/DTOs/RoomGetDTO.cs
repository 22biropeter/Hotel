using Hotel.Models;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Hotel.DTOs
{
    [ModelMetadataType(typeof(Room))]
    public class RoomGetDTO
    {
        public int Id { get; set; }
        public int Number { get; set; }
        public int Floor { get; set; }
        public bool IsActive { get; set; }
        public RoomType RoomType { get; set; }
    }
}
