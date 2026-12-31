
using RestaurantBookingAPI.Models;

namespace RestaurantBookingAPI.IServices
{
    public interface IAIInsightsService
    {
        // Analyse published restaurant reviews and generate AI insights.
        Task<RestaurantAIInsights> AnalyzeRestaurantReviewsAsync(
            int restaurantId,
            int ownerUserId);

        // Get the latest AI insights for a restaurant.
        Task<RestaurantAIInsights?> GetLatestInsightsAsync(
            int restaurantId,
            int ownerUserId);

        // Get previous AI analysis records for a restaurant.
        Task<List<RestaurantAIInsights>> GetInsightsHistoryAsync(
            int restaurantId,
            int ownerUserId);
    }
}
