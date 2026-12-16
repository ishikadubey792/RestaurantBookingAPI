
namespace RestaurantBookingAPI.Models
{
    public class RestaurantListResponse
    {
        public int Id { get; set; }

        public int? OwnerUserId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public string? City { get; set; }

        public string? Description { get; set; }

        public string Phone { get; set; } = string.Empty;

        public string? Email { get; set; }

        public string? CoverImagePath { get; set; }

        public bool IsActive { get; set; }

        public decimal? Latitude { get; set; }

        public decimal? Longitude { get; set; }

        // Published review statistics
        public decimal AverageRating { get; set; }

        public int TotalReviews { get; set; }
    }
}
