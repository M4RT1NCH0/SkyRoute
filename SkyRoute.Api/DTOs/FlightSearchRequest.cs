using System.ComponentModel.DataAnnotations;

namespace SkyRoute.Api.DTOs;

public class FlightSearchRequest
{
    [Required] public string Origin { get; set; } = string.Empty;
    [Required] public string Destination { get; set; } = string.Empty;
    [Required] public DateOnly DepartureDate { get; set; }
    [Range(1, 9)] public int Passengers { get; set; }
    [Required] public string CabinClass { get; set; } = string.Empty;
}
