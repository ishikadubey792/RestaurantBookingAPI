
namespace RestaurantBookingAPI.DTOs.AI
{
    // Represents the complete AI-generated analysis of a restaurant review.
    public class ReviewAIAnalysisResponse
    {
        // Overall sentiment identified from the customer review.
        public string OverallSentiment { get; set; } = string.Empty;

        // Short summary of the customer's feedback.
        public string Summary { get; set; } = string.Empty;

        // Sentiment classification for individual restaurant aspects.
        public ReviewAspectSentiment Aspects { get; set; } = new();

        // Textual evidence supporting each aspect's sentiment classification.
        public ReviewAspectEvidence AspectEvidence { get; set; } = new();

        // Main complaint identified in the review, if any.
        public string? MainComplaint { get; set; }

        // Suggested improvement based on the customer's feedback.
        public string? Suggestion { get; set; }



        // Represents the estimated confidence of the overall sentiment prediction.
        public decimal OverallConfidence { get; set; }

        // Represents the estimated confidence for each restaurant aspect.
        public ReviewAspectConfidence AspectConfidence { get; set; } = new();
    }

    // Represents sentiment classifications for individual restaurant aspects.
    public class ReviewAspectSentiment
    {
        public string Food { get; set; } = string.Empty;
        public string Service { get; set; } = string.Empty;
        public string Ambience { get; set; } = string.Empty;
        public string Pricing { get; set; } = string.Empty;
    }

    // Represents the review text supporting each aspect's sentiment.
    public class ReviewAspectEvidence
    {
        public string? Food { get; set; }
        public string? Service { get; set; }
        public string? Ambience { get; set; }
        public string? Pricing { get; set; }
    }

    // Represents estimated confidence scores for individual restaurant aspects.
    public class ReviewAspectConfidence
    {
        public decimal? Food { get; set; }
        public decimal? Service { get; set; }
        public decimal? Ambience { get; set; }
        public decimal? Pricing { get; set; }
    }
}
