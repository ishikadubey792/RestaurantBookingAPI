
using Microsoft.EntityFrameworkCore;
using RestaurantBookingAPI.Data;
using RestaurantBookingAPI.IRepository;
using RestaurantBookingAPI.Models;

namespace RestaurantBookingAPI.Repositories
{
    public class ReviewAIAnalysisRepository : IReviewAIAnalysisRepository
    {
        private readonly AppDbContext _context;

        public ReviewAIAnalysisRepository(AppDbContext context)
        {
            _context = context;
        }

        // Get AI analysis for a specific review.
        public async Task<ReviewAIAnalysis?> GetByReviewIdAsync(int reviewId)
        {
            return await _context.ReviewAIAnalyses
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.ReviewId == reviewId);
        }

        // Save a new AI analysis record.
        public async Task<ReviewAIAnalysis> AddAsync(ReviewAIAnalysis analysis)
        {
            await _context.ReviewAIAnalyses.AddAsync(analysis);
            await _context.SaveChangesAsync();

            return analysis;
        }

        // Update an existing AI analysis record.
        public async Task<bool> UpdateAsync(ReviewAIAnalysis analysis)
        {
            var existingAnalysis = await _context.ReviewAIAnalyses
                .FirstOrDefaultAsync(a => a.Id == analysis.Id);

            if (existingAnalysis == null)
                return false;

            // Update only the analysis properties.
            existingAnalysis.OverallSentiment = analysis.OverallSentiment;
            existingAnalysis.Summary = analysis.Summary;
            existingAnalysis.FoodSentiment = analysis.FoodSentiment;
            existingAnalysis.ServiceSentiment = analysis.ServiceSentiment;
            existingAnalysis.AmbienceSentiment = analysis.AmbienceSentiment;
            existingAnalysis.PricingSentiment = analysis.PricingSentiment;
            existingAnalysis.AspectEvidence = analysis.AspectEvidence;
            existingAnalysis.OverallConfidence = analysis.OverallConfidence;
            existingAnalysis.AspectConfidence = analysis.AspectConfidence;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
