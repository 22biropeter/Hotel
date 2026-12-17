using Hotel.DTOs.GuestDTOs;

namespace Hotel.DTOs.Reports
{
    public class TopGuestReport
    {
        public GuestGetDTO Guest { get; set; }
        public int BookingCount { get; set; }
        public double TotalSpent { get; set; }
    }
}
