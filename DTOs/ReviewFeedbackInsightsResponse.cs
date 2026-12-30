using System.Text.Json.Serialization;

namespace RestaurantBookingAPI.DTOs.AI
{
    // Represents the complete AI-generated customer feedback insights.
    public class ReviewFeedbackInsightsResponse
    {
        // Contains positive feedback themes identified from customer reviews.
        public List<ReviewFeedbackItem> PositiveFeedback { get; set; } = new();

        // Contains negative feedback and problems identified from customer reviews.
        public List<ReviewFeedbackItem> NegativeFeedback { get; set; } = new();

        // Total number of customer reviews analysed.
        public int ReviewsAnalysed { get; set; }
    }

    // Represents an individual positive or negative feedback insight.
    public class ReviewFeedbackItem
    {
        // Restaurant aspect related to the feedback.
        public string Category { get; set; } = string.Empty;

        // Short title describing the feedback.
        public string Title { get; set; } = string.Empty;

        // Brief explanation of the customer feedback.
        public string Summary { get; set; } = string.Empty;

        // Review numbers used internally to verify the feedback frequency.
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public List<int> SupportingReviewNumbers { get; set; } = new();

        // Actual number of reviews mentioning this feedback, calculated by the backend.
        public int MentionCount { get; set; }
    }
}