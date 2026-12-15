
namespace RestaurantBookingAPI.Models
{
    public class RestaurantReviewReply
    {
        public int Id { get; set; }

        public int ReviewId { get; set; }

        public int OwnerUserId { get; set; }

        public string Reply { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        public RestaurantReview? Review { get; set; }

        public User? Owner { get; set; }
    }
}
