namespace RestaurantBookingAPI.DTOs.AI
{
    // Represents a request containing multiple customer reviews for summarization.
    public class ReviewSummaryRequest
    {
        // Collection of customer review texts to be summarized.
        public List<string> Reviews { get; set; } = new();
    }
}