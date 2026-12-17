using Hotel.DTOs.RoomDTOs;

namespace Hotel.DTOs.Reports
{
    public class RoomRatingReport
    {
        public RoomGetDTO Room { get; set; }
        public double? AverageRating { get; set; }
        public int ReviewCount { get; set; }
    }
}
