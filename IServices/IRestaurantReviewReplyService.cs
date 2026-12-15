
using RestaurantBookingAPI.Models;

namespace RestaurantBookingAPI.IServices
{
    public interface IRestaurantReviewReplyService
    {
        Task<RestaurantReviewReplyResponse> CreateOrUpdateAsync(
            int reviewId,
            int ownerUserId,
            string reply);

        Task<RestaurantReviewReplyResponse?> GetByReviewIdAsync(
            int reviewId);
    }
}
