namespace SkyRoute.Api.DTOs;

public class CreateBookingResponse
{
    public string BookingReference { get; set; } = string.Empty;
    public decimal TotalPrice { get; set; }
    public string Currency { get; set; } = "USD";
    public DateTimeOffset CreatedAt { get; set; }
}
