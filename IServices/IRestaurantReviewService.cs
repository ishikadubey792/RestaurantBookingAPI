
using RestaurantBookingAPI.Models;

namespace RestaurantBookingAPI.IServices
{
    public interface IRestaurantReviewService
    {
        // Create a new review for a completed booking
        Task<RestaurantReviewResponse> CreateAsync(
            CreateRestaurantReviewRequest request,
            int customerId);

        // Get all published reviews using the response model
        Task<List<RestaurantReviewResponse>> GetByRestaurantIdAsync(
            int restaurantId);

        // Get the average rating and star-wise review count
        Task<RestaurantReviewSummary> GetSummaryByRestaurantIdAsync(
            int restaurantId);



        Task<List<RestaurantReviewModerationResponse>> GetOwnerReviewsAsync(
            int restaurantId,
            int ownerUserId
        );

    }
}
