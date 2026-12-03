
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

        // Add a new restaurant review
        public async Task<RestaurantReview> AddAsync(
            RestaurantReview review)
        {
            await _context.RestaurantReviews.AddAsync(review);

            await _context.SaveChangesAsync();

            return review;
        }

        // Get review associated with a particular booking
        public async Task<RestaurantReview?> GetByBookingIdAsync(
            int bookingId)
        {
            return await _context.RestaurantReviews
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.BookingId == bookingId);
        }

        // Get a specific review by its ID
        public async Task<RestaurantReview?> GetByIdAsync(int id)
        {
            return await _context.RestaurantReviews
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        // Get all reviews of a particular restaurant
        public async Task<List<RestaurantReview>> GetByRestaurantIdAsync(
            int restaurantId)
        {
            return await _context.RestaurantReviews
                .AsNoTracking()
                .Where(r => r.RestaurantId == restaurantId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }
    }
}
