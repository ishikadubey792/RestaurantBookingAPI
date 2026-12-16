using RestaurantBookingAPI.Models;

public class RestaurantReviewResponse
{
    public int Id { get; set; }

    public int RestaurantId { get; set; }

    public string? CustomerName { get; set; }

    public int Rating { get; set; }

    public string Comment { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public RestaurantReviewReplyPublicResponse? OwnerReply { get; set; }
}