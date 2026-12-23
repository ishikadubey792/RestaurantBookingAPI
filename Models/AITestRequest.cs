namespace RestaurantBookingAPI.Models
{
    // Represents the request body for testing AI integration.
    public class AITestRequest
    {
        // Prompt that will be sent to the OpenRouter AI model.
        public string Prompt { get; set; } = string.Empty;
    }
}