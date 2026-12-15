
using RestaurantBookingAPI.Exceptions;
using RestaurantBookingAPI.IRepository;
using RestaurantBookingAPI.IServices;
using RestaurantBookingAPI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;

namespace RestaurantBookingAPI.Services
{
    public class RestaurantReviewService : IRestaurantReviewService
    {
        private readonly IRestaurantReviewRepository _reviewRepository;
        private readonly IBookingRepository _bookingRepository;
        private readonly IRestaurantTableRepository _tableRepository;
        private readonly ILogger<RestaurantReviewService> _logger;

        private readonly IRestaurantRepository _restaurantRepository;

        public RestaurantReviewService(
            IRestaurantReviewRepository reviewRepository,
            IBookingRepository bookingRepository,
            IRestaurantTableRepository tableRepository,
            ILogger<RestaurantReviewService> logger,
            IRestaurantRepository restaurantRepository)
        {
            _reviewRepository = reviewRepository;
            _bookingRepository = bookingRepository;
            _tableRepository = tableRepository;
            _logger = logger;
            _restaurantRepository = restaurantRepository;
        }

        // Creates a verified review for a completed booking.
        public async Task<RestaurantReviewResponse> CreateAsync(
            CreateRestaurantReviewRequest request,
            int customerId)
        {
            // 1. Validate rating.
            if (request.Rating < 1 || request.Rating > 5)
            {
                throw new BadRequestException(
                    "Rating must be between 1 and 5.");
            }

            // 2. Validate comment.
            var comment = request.Comment?.Trim();

            if (string.IsNullOrWhiteSpace(comment))
            {
                throw new BadRequestException(
                    "Review comment is required.");
            }

            if (comment.Length > 1000)
            {
                throw new BadRequestException(
                    "Review comment cannot exceed 1000 characters.");
            }

            _logger.LogInformation(
                "Creating review for BookingId: {BookingId}, CustomerId: {CustomerId}",
                request.BookingId,
                customerId);

            // 3. Retrieve booking.
            var booking = await _bookingRepository
                .GetByIdAsync(request.BookingId);

            if (booking == null || booking.CustomerId != customerId)
            {
                throw new NotFoundException(
                    "Booking not found.");
            }

            // 4. Only completed bookings are eligible.
            if (!string.Equals(
                booking.Status,
                "Completed",
                StringComparison.OrdinalIgnoreCase))
            {
                throw new BadRequestException(
                    "You can review only completed bookings.");
            }

            // 5. Ensure scheduled dining time has ended.
            var scheduledEnd = booking.BookingDate.Date.Add(
                booking.EndTime);

            if (scheduledEnd > DateTime.Now)
            {
                throw new BadRequestException(
                    "You cannot review a booking before its scheduled end time.");
            }

            // 6. Check whether a review already exists.
            var existingReview = await _reviewRepository
                .GetByBookingIdAsync(request.BookingId);

            if (existingReview != null)
            {
                throw new BadRequestException(
                    "A review has already been submitted for this booking.");
            }

            // 7. Retrieve table to determine its restaurant.
            var table = await _tableRepository
                .GetByIdAsync(booking.RestaurantTableId);

            if (table == null)
            {
                throw new NotFoundException(
                    "Restaurant table not found.");
            }

            // 8. Create review using trusted backend values.
            var review = new RestaurantReview
            {
                BookingId = booking.Id,
                CustomerId = customerId,
                RestaurantId = table.RestaurantId,
                Rating = request.Rating,
                Comment = comment,
                Status = "Published",
                CreatedAt = DateTime.Now
            };

            try
            {
                var createdReview = await _reviewRepository
                    .AddAsync(review);

                _logger.LogInformation(
                    "Review created successfully. ReviewId: {ReviewId}",
                    createdReview.Id);

                // 9. Return only required response properties.
                return new RestaurantReviewResponse
                {
                    Id = createdReview.Id,
                    RestaurantId = createdReview.RestaurantId,
                    Rating = createdReview.Rating,
                    Comment = createdReview.Comment,
                    CreatedAt = createdReview.CreatedAt
                };
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is SqlException sqlEx &&
                      (sqlEx.Number == 2601 || sqlEx.Number == 2627))
            {
                // Database unique constraint protects against
                // simultaneous duplicate review submissions.
                throw new BadRequestException(
                    "A review has already been submitted for this booking.");
            }
        }

        // Get all published reviews for a restaurant.
        public async Task<List<RestaurantReviewResponse>>
    GetByRestaurantIdAsync(int restaurantId)
        {
            var reviews = await _reviewRepository
                .GetByRestaurantIdAsync(restaurantId);

            return reviews.Select(r => new RestaurantReviewResponse
            {
                Id = r.Id,
                RestaurantId = r.RestaurantId,
                Rating = r.Rating,
                Comment = r.Comment,
                CreatedAt = r.CreatedAt,

                OwnerReply = r.OwnerReply == null
                    ? null
                    : new RestaurantReviewReplyPublicResponse
                    {
                        Reply = r.OwnerReply.Reply,
                        CreatedAt = r.OwnerReply.CreatedAt,
                        UpdatedAt = r.OwnerReply.UpdatedAt
                    }

            }).ToList();
        }

        // Get the rating summary for a restaurant.
        public async Task<RestaurantReviewSummary>
            GetSummaryByRestaurantIdAsync(int restaurantId)
        {
            var summary = await _reviewRepository
                .GetSummaryByRestaurantIdAsync(restaurantId);

            return summary;
        }




        // Get all reviews for a restaurant owned by the authenticated owner.
        public async Task<List<RestaurantReviewModerationResponse>>
            GetOwnerReviewsAsync(int restaurantId, int ownerUserId)
        {
            if (restaurantId <= 0)
            {
                throw new BadRequestException("Invalid restaurant ID.");
            }

            // Verify restaurant ownership.
            var restaurant = await _restaurantRepository
                .GetByIdAndOwnerIdAsync(restaurantId, ownerUserId);

            if (restaurant == null)
            {
                throw new NotFoundException(
                    "Restaurant not found or you do not have permission to access it.");
            }

            // Fetch all reviews, including Pending and Hidden.
            var reviews = await _reviewRepository
                .GetAllByRestaurantIdAsync(restaurantId);

            return reviews.Select(r => new RestaurantReviewModerationResponse
            {
                Id = r.Id,
                RestaurantId = r.RestaurantId,
                Rating = r.Rating,
                Comment = r.Comment,
                Status = r.Status,
                CreatedAt = r.CreatedAt,
                UpdatedAt = r.UpdatedAt
            }).ToList();
        }

    }
}
