
using Microsoft.EntityFrameworkCore;
using RestaurantBookingAPI.Data;
using RestaurantBookingAPI.IRepository;
using RestaurantBookingAPI.Models;

namespace RestaurantBookingAPI.Repositories
{
    public class RestaurantAIInsightsRepository : IRestaurantAIInsightsRepository
    {
        private readonly AppDbContext _context;

        public RestaurantAIInsightsRepository(AppDbContext context)
        {
            _context = context;
        }

        // Get the latest AI insights for a restaurant.
        public async Task<RestaurantAIInsights?> GetLatestByRestaurantIdAsync(
            int restaurantId)
        {
            return await _context.RestaurantAIInsights
                .AsNoTracking()
                .Where(i => i.RestaurantId == restaurantId)
                .OrderByDescending(i => i.CreatedAt)
                .FirstOrDefaultAsync();
        }

        // Get previous AI analysis records for a restaurant.
        public async Task<List<RestaurantAIInsights>> GetHistoryByRestaurantIdAsync(
            int restaurantId)
        {
            return await _context.RestaurantAIInsights
                .AsNoTracking()
                .Where(i => i.RestaurantId == restaurantId)
                .OrderByDescending(i => i.CreatedAt)
                .ToListAsync();
        }

        // Save new restaurant AI insights.
        public async Task<RestaurantAIInsights> AddAsync(
            RestaurantAIInsights insights)
        {
            await _context.RestaurantAIInsights.AddAsync(insights);
            await _context.SaveChangesAsync();

            return insights;
        }

        // Update an existing restaurant AI insights record.
        public async Task<bool> UpdateAsync(
            RestaurantAIInsights insights)
        {
            var existingInsights = await _context.RestaurantAIInsights
                .FirstOrDefaultAsync(i => i.Id == insights.Id);

            if (existingInsights == null)
                return false;

            // Update the existing insights properties.
            existingInsights.PositiveFeedback = insights.PositiveFeedback;
            existingInsights.NegativeFeedback = insights.NegativeFeedback;
            existingInsights.SourceReviewIds = insights.SourceReviewIds;
            existingInsights.ReviewsAnalysed = insights.ReviewsAnalysed;
            existingInsights.AnalysisStatus = insights.AnalysisStatus;
            existingInsights.AnalysisVersion = insights.AnalysisVersion;
            existingInsights.ModelName = insights.ModelName;
            existingInsights.CompletedAt = insights.CompletedAt;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
