
using RestaurantBookingAPI.Models;

namespace RestaurantBookingAPI.IServices
{
    public interface IRestaurantReviewService
    {
        Task<RestaurantReview> CreateAsync(
            CreateRestaurantReviewRequest request,
            int customerId);

        Task<List<RestaurantReview>> GetByRestaurantIdAsync(
            int restaurantId);
    }
}
