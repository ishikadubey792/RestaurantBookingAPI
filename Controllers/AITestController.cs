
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
    }
}
