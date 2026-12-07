using Hotel.Models;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Hotel.DTOs
{
    [ModelMetadataType(typeof(RoomType))]
    public class RoomTypeGetDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Capacity { get; set; }
        public double PricePerNight { get; set; }
        public string? Description { get; set; }
    }
}
