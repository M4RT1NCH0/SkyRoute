namespace SkyRoute.Api.DTOs;

public class FlightSearchResponse
{
    public bool IsInternational { get; set; }
    public string Currency { get; set; } = "USD";
    public List<FlightResultDto> Results { get; set; } = [];
}
