
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using RestaurantBookingAPI.IServices;
using RestaurantBookingAPI.IRepository;
using RestaurantBookingAPI.Models;
using RestaurantBookingAPI.Common;

namespace RestaurantBookingAPI.Controllers
{
    [ApiController]
    [Route("api/reviews")]
    public class RestaurantReviewController : ControllerBase
    {
        private readonly IRestaurantReviewService _reviewService;
        private readonly ICustomerRepository _customerRepository;

        private readonly IRestaurantReviewReplyService _replyService;

        public RestaurantReviewController(
            IRestaurantReviewService reviewService,
            ICustomerRepository customerRepository,
            IRestaurantReviewReplyService replyService)
        {
            _reviewService = reviewService;
            _customerRepository = customerRepository;
            _replyService = replyService;
        }

        // Resolves authenticated UserId to CustomerId.
        private async Task<int?> GetAuthenticatedCustomerIdAsync()
        {
            var userIdValue = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdValue, out int userId))
                return null;

            var customer = await _customerRepository
                .GetByUserIdAsync(userId);

            return customer?.Id;
        }

        // Resolves authenticated UserId for restaurant owner.
        private int? GetAuthenticatedOwnerUserId()
        {
            var userIdValue =
                User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirst("sub")?.Value;

            if (!int.TryParse(userIdValue, out int userId))
                return null;

            return userId;
        }

        // POST: api/reviews
        // Only authenticated customers can submit reviews.
        [HttpPost]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> Create(
            [FromBody] CreateRestaurantReviewRequest request)
        {
            if (request == null)
                return BadRequest("Invalid review request.");

            var customerId = await GetAuthenticatedCustomerIdAsync();

            if (customerId == null)
                return Unauthorized();

            var createdReview = await _reviewService.CreateAsync(
                request,
                customerId.Value);

            return ApiResponseHelper.Ok(
                this,
                "Restaurant review submitted successfully.",
                createdReview);
        }

        // GET: api/reviews/restaurant/{restaurantId}
        // Public endpoint: Published reviews only.
        [HttpGet("restaurant/{restaurantId}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetByRestaurantId(
            int restaurantId)
        {
            if (restaurantId <= 0)
                return BadRequest("Invalid restaurant ID.");

            var reviews = await _reviewService
                .GetByRestaurantIdAsync(restaurantId);

            return ApiResponseHelper.Ok(
                this,
                "Restaurant reviews fetched successfully.",
                reviews);
        }

        // GET: api/reviews/restaurant/{restaurantId}/summary
        // Public endpoint: Published reviews only.
        [HttpGet("restaurant/{restaurantId}/summary")]
        [AllowAnonymous]
        public async Task<IActionResult> GetSummaryByRestaurantId(
            int restaurantId)
        {
            if (restaurantId <= 0)
                return BadRequest("Invalid restaurant ID.");

            var summary = await _reviewService
                .GetSummaryByRestaurantIdAsync(restaurantId);

            return ApiResponseHelper.Ok(
                this,
                "Restaurant rating summary fetched successfully.",
                summary);
        }

        // GET: api/reviews/owner/restaurant/{restaurantId}
        // Restaurant owner can view all statuses of their own reviews.
        [HttpGet("owner/restaurant/{restaurantId}")]
        [Authorize(Roles = "RestaurantOwner")]
        public async Task<IActionResult> GetOwnerReviews(
            int restaurantId)
        {
            if (restaurantId <= 0)
                return BadRequest("Invalid restaurant ID.");

            var ownerUserId = GetAuthenticatedOwnerUserId();

            if (ownerUserId == null)
                return Unauthorized();

            var reviews = await _reviewService.GetOwnerReviewsAsync(
                restaurantId,
                ownerUserId.Value);

            return ApiResponseHelper.Ok(
                this,
                "Restaurant reviews fetched successfully.",
                reviews);
        }


        



        // PUT: api/reviews/owner/{reviewId}/reply
        [HttpPut("owner/{reviewId}/reply")]
        [Authorize(Roles = "RestaurantOwner")]
        public async Task<IActionResult> CreateOrUpdateReply(
            int reviewId,
            [FromBody] CreateRestaurantReviewReplyRequest request)
        {
            if (reviewId <= 0)
                return BadRequest("Invalid review ID.");

            if (request == null)
                return BadRequest("Invalid reply request.");

            var ownerUserId = GetAuthenticatedOwnerUserId();

            if (ownerUserId == null)
                return Unauthorized();

            var result = await _replyService.CreateOrUpdateAsync(
                reviewId,
                ownerUserId.Value,
                request.Reply);

            return ApiResponseHelper.Ok(
                this,
                "Restaurant review reply saved successfully.",
                result);
        }

    }
}
