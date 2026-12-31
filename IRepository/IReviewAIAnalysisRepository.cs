
using RestaurantBookingAPI.Models;

namespace RestaurantBookingAPI.IRepository
{
    public interface IReviewAIAnalysisRepository
    {
        // Get AI analysis for a specific review.
        Task<ReviewAIAnalysis?> GetByReviewIdAsync(int reviewId);

        // Save a new AI analysis record.
        Task<ReviewAIAnalysis> AddAsync(ReviewAIAnalysis analysis);

        // Update an existing AI analysis record.
        Task<bool> UpdateAsync(ReviewAIAnalysis analysis);
    }
}
