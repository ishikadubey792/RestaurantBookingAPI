
namespace RestaurantBookingAPI.Models
{
    public class ReviewAIAnalysis
    {
        public int Id { get; set; }

        // Reference to the original customer review.
        public int ReviewId { get; set; }

        // Overall sentiment identified by AI.
        public string OverallSentiment { get; set; } = string.Empty;

        // Short AI-generated summary of the review.
        public string Summary { get; set; } = string.Empty;

        // Sentiment for individual restaurant aspects.
        public string FoodSentiment { get; set; } = string.Empty;

        public string ServiceSentiment { get; set; } = string.Empty;

        public string AmbienceSentiment { get; set; } = string.Empty;

        public string PricingSentiment { get; set; } = string.Empty;

        // JSON string containing evidence for each aspect.
        public string AspectEvidence { get; set; } = "{}";

        // Overall AI confidence score between 0 and 100.
        public decimal OverallConfidence { get; set; }

        // JSON string containing individual aspect confidence scores.
        public string AspectConfidence { get; set; } = "{}";

        // Date and time when AI analysis was created.
        public DateTime CreatedAt { get; set; }

        // Navigation property to the original review.
        public RestaurantReview? Review { get; set; }
    }
}
