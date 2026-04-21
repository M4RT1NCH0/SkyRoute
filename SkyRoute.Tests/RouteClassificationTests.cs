using SkyRoute.Infrastructure.SeedData;
using Xunit;

namespace SkyRoute.Tests;

public class RouteClassificationTests
{
    private static readonly Dictionary<string, string> Countries =
        AirportSeed.Airports.ToDictionary(a => a.Code, a => a.Country);

    [Theory]
    [InlineData("EZE", "AEP", false)]   // Both Argentina → domestic
    [InlineData("EZE", "COR", false)]   // Both Argentina → domestic
    [InlineData("JFK", "MIA", false)]   // Both United States → domestic
    [InlineData("EZE", "JFK", true)]    // Argentina → United States → international
    [InlineData("LAX", "COR", true)]    // United States → Argentina → international
    public void RouteIsInternational_ReturnsCorrectClassification(string origin, string destination, bool expectedIsInternational)
    {
        var isInternational = Countries[origin] != Countries[destination];
        Assert.Equal(expectedIsInternational, isInternational);
    }
}
