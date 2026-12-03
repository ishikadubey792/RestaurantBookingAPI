using RestaurantBookingAPI.Models;

namespace RestaurantBookingAPI.IRepository
{
    public interface IRestaurantReviewRepository
    {
        Task<RestaurantReview> AddAsync(RestaurantReview review);

        Task<RestaurantReview?> GetByBookingIdAsync(int bookingId);

        Task<RestaurantReview?> GetByIdAsync(int id);

        Task<List<RestaurantReview>> GetByRestaurantIdAsync(
            int restaurantId);
    }
}