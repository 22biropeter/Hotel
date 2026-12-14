using Hotel.Models;

namespace Hotel.DTOs.ReviewDTOs
{
    public class ReviewPostDTO
    {
        public int BookingId { get; set; }
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; }

        public static Review ToReview(ReviewPostDTO reviewPostDTO)
        {
            return new Review
            {
                BookingId = reviewPostDTO.BookingId,
                Rating = reviewPostDTO.Rating,
                Comment = reviewPostDTO.Comment,
                CreatedAt = reviewPostDTO.CreatedAt
            };
        }
    }
}
