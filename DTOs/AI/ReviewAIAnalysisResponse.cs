
namespace RestaurantBookingAPI.DTOs.AI
{
    // Represents the complete AI-generated analysis of a restaurant review.
    public class ReviewAIAnalysisResponse
    {
        // Overall sentiment identified from the customer review.
        public string OverallSentiment { get; set; } = string.Empty;

        // Short summary of the customer's feedback.
        public string Summary { get; set; } = string.Empty;

        // Sentiment analysis for individual restaurant aspects.
        public ReviewAspectSentiment Aspects { get; set; } = new();

        // Main complaint identified in the review, if any.
        public string? MainComplaint { get; set; }

        // Suggested improvement based on the customer's feedback.
        public string? Suggestion { get; set; }
    }

    // Represents sentiment analysis for individual restaurant aspects.
    public class ReviewAspectSentiment
    {
        public string Food { get; set; } = string.Empty;

        public string Service { get; set; } = string.Empty;

        public string Ambience { get; set; } = string.Empty;

        public string Pricing { get; set; } = string.Empty;
    }
}
