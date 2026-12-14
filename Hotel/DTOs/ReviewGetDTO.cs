using Hotel.Models;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Hotel.DTOs
{
    [ModelMetadataType(typeof(Review))]
    public class ReviewGetDTO
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; }

        public BookingGetDTO Booking { get; set; }

        public static ReviewGetDTO FromReview(Review review)
        {
            return new ReviewGetDTO
            {
                Id = review.Id,
                BookingId = review.BookingId,
                Rating = review.Rating,
                Comment = review.Comment,
                CreatedAt = review.CreatedAt,
                Booking = BookingGetDTO.FromBooking(review.Booking)
            };
        }
    }
}
