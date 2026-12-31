
using RestaurantBookingAPI.Models;

namespace RestaurantBookingAPI.IRepository
{
    public interface IRestaurantAIInsightsRepository
    {
        // Get the latest AI insights for a restaurant.
        Task<RestaurantAIInsights?> GetLatestByRestaurantIdAsync(
            int restaurantId);

        // Get previous AI analysis records for a restaurant.
        Task<List<RestaurantAIInsights>> GetHistoryByRestaurantIdAsync(
            int restaurantId);

        // Save new restaurant AI insights.
        Task<RestaurantAIInsights> AddAsync(
            RestaurantAIInsights insights);

        // Update an existing restaurant AI insights record.
        Task<bool> UpdateAsync(
            RestaurantAIInsights insights);
    }
}
