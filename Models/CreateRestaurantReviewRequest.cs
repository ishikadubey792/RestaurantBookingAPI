
namespace RestaurantBookingAPI.Models
{
    public class CreateRestaurantReviewRequest
    {
        public int BookingId { get; set; }

        public int Rating { get; set; }

        public string Comment { get; set; } = string.Empty;
    }
}
