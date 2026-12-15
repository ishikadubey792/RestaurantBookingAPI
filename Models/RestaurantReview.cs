
namespace RestaurantBookingAPI.Models
{
    public class RestaurantReview
    {
        public int Id { get; set; }

        // Restaurant receiving the review
        public int RestaurantId { get; set; }

        // Customer who submitted the review
        public int CustomerId { get; set; }

        // Actual completed booking associated with review
        public int BookingId { get; set; }

        // Rating between 1 and 5
        public int Rating { get; set; }

        // Customer feedback
        public string Comment { get; set; } = string.Empty;

        // Published, Pending, Hidden
        public string Status { get; set; } = "Published";

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        public Restaurant? Restaurant { get; set; }

        public Customer? Customer { get; set; }

        public Booking? Booking { get; set; }

        public RestaurantReviewReply? OwnerReply { get; set; }
    }
}
