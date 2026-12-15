
using RestaurantBookingAPI.Exceptions;
using RestaurantBookingAPI.IRepository;
using RestaurantBookingAPI.IServices;
using RestaurantBookingAPI.Models;

namespace RestaurantBookingAPI.Services
{
    public class RestaurantReviewReplyService
        : IRestaurantReviewReplyService
    {
        private readonly IRestaurantReviewReplyRepository _replyRepository;
        private readonly IRestaurantReviewRepository _reviewRepository;
        private readonly IRestaurantRepository _restaurantRepository;
        private readonly ILogger<RestaurantReviewReplyService> _logger;

        public RestaurantReviewReplyService(
            IRestaurantReviewReplyRepository replyRepository,
            IRestaurantReviewRepository reviewRepository,
            IRestaurantRepository restaurantRepository,
            ILogger<RestaurantReviewReplyService> logger)
        {
            _replyRepository = replyRepository;
            _reviewRepository = reviewRepository;
            _restaurantRepository = restaurantRepository;
            _logger = logger;
        }

        // Owner creates a reply or updates their existing reply.
        public async Task<RestaurantReviewReplyResponse> CreateOrUpdateAsync(
            int reviewId,
            int ownerUserId,
            string reply)
        {
            if (reviewId <= 0)
                throw new BadRequestException("Invalid review ID.");

            reply = reply?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(reply))
                throw new BadRequestException("Reply is required.");

            if (reply.Length > 1000)
                throw new BadRequestException(
                    "Reply cannot exceed 1000 characters.");

            // Retrieve the original review.
            var review = await _reviewRepository.GetByIdAsync(reviewId);

            if (review == null)
                throw new NotFoundException("Review not found.");

            // Verify restaurant ownership.
            var restaurant = await _restaurantRepository
                .GetByIdAndOwnerIdAsync(
                    review.RestaurantId,
                    ownerUserId);

            if (restaurant == null)
                throw new NotFoundException(
                    "Review not found or you do not have permission to reply.");

            // Only published reviews can receive public replies.
            if (!string.Equals(
                review.Status,
                "Published",
                StringComparison.OrdinalIgnoreCase))
            {
                throw new BadRequestException(
                    "You can reply only to published reviews.");
            }

            // Check whether a reply already exists.
            var existingReply = await _replyRepository
                .GetByReviewIdAsync(reviewId);

            if (existingReply == null)
            {
                // Create a new reply.
                var newReply = new RestaurantReviewReply
                {
                    ReviewId = reviewId,
                    OwnerUserId = ownerUserId,
                    Reply = reply,
                    CreatedAt = DateTime.Now
                };

                existingReply = await _replyRepository.AddAsync(newReply);
            }
            else
            {
                // Only the original owner can update their reply.
                if (existingReply.OwnerUserId != ownerUserId)
                {
                    throw new BadRequestException(
                        "You cannot modify another owner's reply.");
                }

                existingReply.Reply = reply;

                await _replyRepository.UpdateAsync(existingReply);

                existingReply = await _replyRepository
                    .GetByReviewIdAsync(reviewId);

                if (existingReply == null)
                    throw new NotFoundException("Review reply not found.");
            }

            _logger.LogInformation(
                "Reply saved for ReviewId: {ReviewId}, OwnerUserId: {OwnerUserId}",
                reviewId,
                ownerUserId);

            return new RestaurantReviewReplyResponse
            {
                Id = existingReply.Id,
                ReviewId = existingReply.ReviewId,
                OwnerUserId = existingReply.OwnerUserId,
                Reply = existingReply.Reply,
                CreatedAt = existingReply.CreatedAt,
                UpdatedAt = existingReply.UpdatedAt
            };
        }

        // Retrieve a reply using its review ID.
        public async Task<RestaurantReviewReplyResponse?> GetByReviewIdAsync(
            int reviewId)
        {
            if (reviewId <= 0)
                throw new BadRequestException("Invalid review ID.");

            var reply = await _replyRepository
                .GetByReviewIdAsync(reviewId);

            if (reply == null)
                return null;

            return new RestaurantReviewReplyResponse
            {
                Id = reply.Id,
                ReviewId = reply.ReviewId,
                OwnerUserId = reply.OwnerUserId,
                Reply = reply.Reply,
                CreatedAt = reply.CreatedAt,
                UpdatedAt = reply.UpdatedAt
            };
        }
    }
}
