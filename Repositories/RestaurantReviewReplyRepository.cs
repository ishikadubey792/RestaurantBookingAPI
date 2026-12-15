
using Microsoft.EntityFrameworkCore;
using RestaurantBookingAPI.Data;
using RestaurantBookingAPI.IRepository;
using RestaurantBookingAPI.Models;

namespace RestaurantBookingAPI.Repositories
{
    public class RestaurantReviewReplyRepository
        : IRestaurantReviewReplyRepository
    {
        private readonly AppDbContext _context;

        public RestaurantReviewReplyRepository(
            AppDbContext context)
        {
            _context = context;
        }

        public async Task<RestaurantReviewReply> AddAsync(
            RestaurantReviewReply reply)
        {
            await _context.RestaurantReviewReplies.AddAsync(reply);

            await _context.SaveChangesAsync();

            return reply;
        }

        public async Task<RestaurantReviewReply?> GetByReviewIdAsync(
            int reviewId)
        {
            return await _context.RestaurantReviewReplies
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.ReviewId == reviewId);
        }

        public async Task<bool> UpdateAsync(
            RestaurantReviewReply reply)
        {
            var existingReply = await _context.RestaurantReviewReplies
                .FirstOrDefaultAsync(r => r.Id == reply.Id);

            if (existingReply == null)
                return false;

            existingReply.Reply = reply.Reply;
            existingReply.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
