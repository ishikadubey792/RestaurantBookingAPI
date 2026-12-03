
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

        public RestaurantReviewController(
            IRestaurantReviewService reviewService,
            ICustomerRepository customerRepository)
        {
            _reviewService = reviewService;
            _customerRepository = customerRepository;
        }

        // Resolves authenticated UserId to CustomerId.
        private async Task<int?> GetAuthenticatedCustomerIdAsync()
        {
            var userIdValue = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdValue, out int userId))
            {
                return null;
            }

            var customer = await _customerRepository
                .GetByUserIdAsync(userId);

            return customer?.Id;
        }

        // POST: api/reviews
        // Only authenticated customers can submit reviews.
        [HttpPost]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> Create(
            [FromBody] CreateRestaurantReviewRequest request)
        {
            var customerId = await GetAuthenticatedCustomerIdAsync();

            if (customerId == null)
            {
                return Unauthorized();
            }

            var createdReview = await _reviewService.CreateAsync(
                request,
                customerId.Value);

            return ApiResponseHelper.Ok(
                this,
                "Restaurant review submitted successfully.",
                createdReview);
        }

        // GET: api/reviews/restaurant/1
        // Public endpoint for published restaurant reviews.
        [HttpGet("restaurant/{restaurantId}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetByRestaurantId(int restaurantId)
        {
            if (restaurantId <= 0)
            {
                return BadRequest("Invalid restaurant ID.");
            }

            var reviews = await _reviewService
                .GetByRestaurantIdAsync(restaurantId);

            return ApiResponseHelper.Ok(
                this,
                "Restaurant reviews fetched successfully.",
                reviews);
        }
    }
}
