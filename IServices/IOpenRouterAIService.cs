using RestaurantBookingAPI.DTOs.AI;

namespace RestaurantBookingAPI.IServices
{
    // Defines the contract for communicating with the OpenRouter AI API.
    public interface IOpenRouterAIService
    {
        // Sends a prompt to the AI model and returns its generated response.
        // GenerateResponseAsync() — AI model ko prompt bhejne aur response receive
        // karne ke liye method.
        Task<string> GenerateResponseAsync(
            string prompt,
            CancellationToken cancellationToken = default
        );

        //CancellationToken — request ko zaroorat padne par cancel karne
        //mein help karta hai.




        // Analyses a restaurant review using AI and returns structured sentiment analysis.
        // The AI-generated JSON response will be converted into ReviewAIAnalysisResponse DTO.
        Task<ReviewAIAnalysisResponse> AnalyzeReviewAsync(
            string review,
            CancellationToken cancellationToken = default
        );
    }
}