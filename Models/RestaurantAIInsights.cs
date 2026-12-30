
namespace RestaurantBookingAPI.Models
{
    public class RestaurantAIInsights
    {
        public int Id { get; set; }

        // Reference to the restaurant.
        public int RestaurantId { get; set; }

        // JSON containing positive customer feedback themes.
        public string PositiveFeedback { get; set; } = "[]";

        // JSON containing negative customer feedback themes.
        public string NegativeFeedback { get; set; } = "[]";

        // JSON containing IDs of reviews used in this analysis.
        public string SourceReviewIds { get; set; } = "[]";

        // Total number of reviews analysed.
        public int ReviewsAnalysed { get; set; }

        // Pending, Processing, Completed or Failed.
        public string AnalysisStatus { get; set; } = "Pending";

        // Version of the AI analysis prompt or logic.
        public int AnalysisVersion { get; set; } = 1;

        // Name of the AI model used for analysis.
        public string ModelName { get; set; } = string.Empty;

        // Date and time when analysis was created.
        public DateTime CreatedAt { get; set; }

        // Date and time when analysis was completed.
        public DateTime? CompletedAt { get; set; }

        // Navigation property to the restaurant.
        public Restaurant? Restaurant { get; set; }
    }
}
