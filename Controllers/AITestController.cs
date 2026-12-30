
using Microsoft.AspNetCore.Mvc;
using RestaurantBookingAPI.IServices;
using RestaurantBookingAPI.Models;
using RestaurantBookingAPI.DTOs.AI;

namespace RestaurantBookingAPI.Controllers
{
    // Temporary controller for testing OpenRouter AI integration.
    // These endpoints should be restricted to development environments.
    [ApiController]
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("api/ai-test")]
    public class AITestController : ControllerBase
    {
        private readonly IOpenRouterAIService _openRouterAIService;

        // Inject the AI service through constructor dependency injection.
        public AITestController(IOpenRouterAIService openRouterAIService)
        {
            _openRouterAIService = openRouterAIService;
        }

        // Sends a general prompt to the AI model and returns its text response.
        [HttpPost("generate")]
        public async Task<IActionResult> GenerateResponse(
            [FromBody] AITestRequest request,
            CancellationToken cancellationToken)
        {
            // Validate the incoming prompt.
            if (string.IsNullOrWhiteSpace(request.Prompt))
            {
                return BadRequest(new
                {
                    message = "Prompt cannot be empty."
                });
            }

            // Generate an AI response using the OpenRouter service.
            var aiResponse = await _openRouterAIService.GenerateResponseAsync(
                request.Prompt,
                cancellationToken);

            // Return the generated AI response.
            return Ok(new
            {
                success = true,
                response = aiResponse
            });
        }

        // Analyses a restaurant review and returns structured AI sentiment analysis.
        [HttpPost("analyze-review")]
        public async Task<IActionResult> AnalyzeReview(
            [FromBody] ReviewAIAnalysisRequest request,
            CancellationToken cancellationToken)
        {
            // Validate that the incoming restaurant review is not empty.
            if (string.IsNullOrWhiteSpace(request.Review))
            {
                return BadRequest(new
                {
                    message = "Review cannot be empty."
                });
            }

            // Analyse the review using the OpenRouter AI service.
            var analysis = await _openRouterAIService.AnalyzeReviewAsync(
                request.Review,
                cancellationToken);

            // Return the structured AI analysis.
            return Ok(new
            {
                success = true,
                response = analysis
            });
        }

        // Generates a combined AI summary of multiple restaurant reviews.
        [HttpPost("summarize-reviews")]
        public async Task<IActionResult> SummarizeReviews(
            [FromBody] ReviewSummaryRequest request,
            CancellationToken cancellationToken)
        {
            // Validate the incoming review collection.
            if (request.Reviews == null || request.Reviews.Count == 0)
            {
                return BadRequest(new
                {
                    message = "At least one review is required."
                });
            }

            // Generate a combined summary using the AI service.
            var summary = await _openRouterAIService.SummarizeReviewsAsync(
                request.Reviews,
                cancellationToken);

            // Return the structured AI summary.
            return Ok(new
            {
                success = true,
                response = summary
            });
        }


        // Analyses multiple reviews and returns positive and negative feedback insights.
        [HttpPost("analyze-feedback-insights")]
        public async Task<IActionResult> AnalyzeFeedbackInsights(
            [FromBody] ReviewSummaryRequest request,
            CancellationToken cancellationToken)
        {
            // Validate the incoming review collection.
            if (request.Reviews == null || request.Reviews.Count == 0)
            {
                return BadRequest(new
                {
                    message = "At least one review is required."
                });
            }

            // Generate positive and negative feedback insights using AI.
            var insights = await _openRouterAIService.AnalyzeFeedbackInsightsAsync(
                request.Reviews,
                cancellationToken);

            // Return the structured feedback insights.
            return Ok(new
            {
                success = true,
                response = insights
            });
        }
    }
}
