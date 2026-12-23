namespace RestaurantBookingAPI.DTOs.AI
{
    // Represents the incoming request containing a restaurant review for AI analysis.
    public class ReviewAIAnalysisRequest
    {
        // Customer review text that will be analysed by the AI service.
        public string Review { get; set; } = string.Empty;
    }
}