
namespace RestaurantBookingAPI.Models
{
    public class RestaurantReview
    {
        public int Id { get; set; } // Unique identifier for each review.

        public int RestaurantId { get; set; } // Review ko specific restaurant se link karne ke liye.

        public int UserId { get; set; }// Review ko submit karne wale user ko identify karne ke liye.

        public int BookingId { get; set; } // Review ko actual completed booking se link karne ke liye.

        public int Rating { get; set; } // 1–5 stars.

        public string Comment { get; set; } = string.Empty; // User feedback and review content.

        public string Status { get; set; } = "Published"; // Moderation and visibility control.

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        public Restaurant? Restaurant { get; set; }

        public User? User { get; set; }

        public Booking? Booking { get; set; }
    }
}