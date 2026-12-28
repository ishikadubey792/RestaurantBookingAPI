
namespace RestaurantBookingAPI.DTOs.AI
{
    // Represents the AI-generated summary of multiple restaurant reviews.
    public class ReviewSummaryResponse
    {
        // Overall summary of customer feedback.
        public string OverallSummary { get; set; } = string.Empty;

        // Common positive themes identified across customer reviews.
        public List<string> PositiveThemes { get; set; } = new();

        // Common areas that customers believe need improvement.
        public List<string> AreasToImprove { get; set; } = new();

        // Frequently reported customer complaints.
        public List<string> RecurringComplaints { get; set; } = new();

        // Total number of reviews included in the summary.
        public int ReviewsAnalysed { get; set; }
    }
}
