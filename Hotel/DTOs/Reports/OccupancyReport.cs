using Hotel.DTOs.RoomTypeDTOs;

namespace Hotel.DTOs.Reports
{
    public class OccupancyReport
    {
        public RoomTypeGetDTO RoomType { get; set; }
        public int TotalRoomCount { get; set; }
        public int AvailableRoomCount { get; set; }
        public int OccupiedRoomCount { get; set; }
    }
}
