
namespace RestaurantBookingAPI.Models
{
    public class RestaurantReviewModerationResponse
    {
        public int Id { get; set; }

        public int RestaurantId { get; set; }

        public int Rating { get; set; }

        public string Comment { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
