
using Microsoft.EntityFrameworkCore;
using RestaurantBookingAPI.Data;
using RestaurantBookingAPI.IRepository;
using RestaurantBookingAPI.Models;

namespace RestaurantBookingAPI.Repositories
{
    public class RestaurantReviewRepository : IRestaurantReviewRepository
    {
        private readonly AppDbContext _context;

        public RestaurantReviewRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<RestaurantReview> AddAsync(
            RestaurantReview review)
        {
            await _context.RestaurantReviews.AddAsync(review);
            await _context.SaveChangesAsync();

            return review;
        }

        public async Task<RestaurantReview?> GetByBookingIdAsync(
            int bookingId)
        {
            return await _context.RestaurantReviews
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.BookingId == bookingId);
        }

        public async Task<RestaurantReview?> GetByIdAsync(int id)
        {
            return await _context.RestaurantReviews
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        // Public: Only Published reviews.
        public async Task<List<RestaurantReview>> GetByRestaurantIdAsync(
    int restaurantId)
        {
            return await _context.RestaurantReviews
                .AsNoTracking()
                .Include(r => r.OwnerReply)
                .Include(r => r.Customer)
                .Where(r =>
                    r.RestaurantId == restaurantId &&
                    r.Status == "Published")
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        // Owner: All reviews, regardless of status.
        public async Task<List<RestaurantReview>> GetAllByRestaurantIdAsync(
            int restaurantId)
        {
            return await _context.RestaurantReviews
                .AsNoTracking()
                .Where(r => r.RestaurantId == restaurantId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        // Update review visibility status.
        public async Task<bool> UpdateStatusAsync(
            int reviewId,
            string status)
        {
            var review = await _context.RestaurantReviews
                .FirstOrDefaultAsync(r => r.Id == reviewId);

            if (review == null)
                return false;

            review.Status = status;
            review.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<RestaurantReviewSummary>
            GetSummaryByRestaurantIdAsync(int restaurantId)
        {
            var summary = await _context.RestaurantReviews
                .AsNoTracking()
                .Where(r =>
                    r.RestaurantId == restaurantId &&
                    r.Status == "Published")
                .GroupBy(r => r.RestaurantId)
                .Select(g => new RestaurantReviewSummary
                {
                    RestaurantId = g.Key,
                    TotalReviews = g.Count(),

                    AverageRating = Math.Round(
                        g.Average(r => (decimal)r.Rating), 2),

                    FiveStarCount = g.Count(r => r.Rating == 5),
                    FourStarCount = g.Count(r => r.Rating == 4),
                    ThreeStarCount = g.Count(r => r.Rating == 3),
                    TwoStarCount = g.Count(r => r.Rating == 2),
                    OneStarCount = g.Count(r => r.Rating == 1)
                })
                .FirstOrDefaultAsync();

            return summary ?? new RestaurantReviewSummary
            {
                RestaurantId = restaurantId,
                AverageRating = 0,
                TotalReviews = 0,
                FiveStarCount = 0,
                FourStarCount = 0,
                ThreeStarCount = 0,
                TwoStarCount = 0,
                OneStarCount = 0
            };
        }
    }
}
