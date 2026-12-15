
using RestaurantBookingAPI.Models;

namespace RestaurantBookingAPI.IRepository
{
    public interface IRestaurantReviewReplyRepository
    {
        Task<RestaurantReviewReply> AddAsync(
            RestaurantReviewReply reply);

        Task<RestaurantReviewReply?> GetByReviewIdAsync(
            int reviewId);

        Task<bool> UpdateAsync(
            RestaurantReviewReply reply);
    }
}
