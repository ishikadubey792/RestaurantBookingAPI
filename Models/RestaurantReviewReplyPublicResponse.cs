
namespace RestaurantBookingAPI.Models
{
    public class RestaurantReviewReplyPublicResponse
    {
        public string Reply { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
