using Hotel.Models;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Hotel.DTOs.ReviewDTOs
{
    [ModelMetadataType(typeof(Review))]
    public class ReviewPutDTO
    {
        public int BookingId { get; set; }
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; }

        public static void SetReview(Review reviewOld, ReviewPutDTO reviewNew)
        {
            reviewOld.BookingId = reviewNew.BookingId;
            reviewOld.Rating = reviewNew.Rating;
            reviewOld.Comment = reviewNew.Comment;
            reviewOld.CreatedAt = reviewNew.CreatedAt;
        }
    }
}
